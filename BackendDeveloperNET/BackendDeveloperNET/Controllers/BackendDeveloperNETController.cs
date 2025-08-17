using BackendDeveloperNET;
using BackendDeveloperNET.Data;
using BackendDeveloperNET.DTOs;
using BackendDeveloperNET.Models;
using BackendDeveloperNET.Models.DTOs;
using Dapper;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Crypto.Engines;
using Polly;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Transactions;
using System.Xml.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;
using BackendDeveloperNET.Services;
using Microsoft.AspNetCore.Identity;


namespace BackendDeveloperNET.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BackendDeveloperNETController : ControllerBase
    {

        private readonly EmployeeDbContext _context;   
           
        public BackendDeveloperNETController( EmployeeDbContext context)
        {
                  
            _context = context;
        }

        /// <summary>
        /// Enpoint que crea un nuevo empleado en la base de datos.
        /// 
        /// Este endpoint recibe un DTO con los datos básicos de un empleado y lo registra.
        /// Es necesario que el departamento indicado ya exista (por eso se sugiere crear departamentos primero).
        /// 
        /// Después de guardar, retorna los primeros 200 empleados registrados (incluyendo el nuevo).
        /// </summary>      
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("api/employees")]
        public async Task<ActionResult<IEnumerable<object>>> PostEmployee(CreateEmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                CurrentPosition = dto.CurrentPosition,
                Salary = dto.Salary,
                DepartmentId = dto.DepartmentId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var empleados = await _context.Employees
                .Select(e => new
                {
                    e.EmployeeId,
                    e.Name,
                    e.CurrentPosition,
                    e.Salary,
                    e.DepartmentId
                })
                .Take(200)
                .ToListAsync();

            return Ok(empleados);
        }

        /// <summary>
        /// Obtiene una lista de todos los empleados registrados en la base de datos.
        /// 
        /// Endpoint utilizado para consultar los datos básicos de los empleados.
        /// Muestra listado general.
        /// </summary>
        /// <returns>
        /// Una lista de empleados con sus propiedades principales:
        /// ID, nombre, posición actual, salario e ID del departamento.
        /// </returns>
        [Authorize(Roles = "User")]
        [HttpGet]
        [Route("api/employees")]        
        //[AllowAnonymous]
        public async Task<ActionResult<IEnumerable<object>>> GetEmployees()
        {
            var empleados = await _context.Employees
                .Select(e => new
                {
                    e.EmployeeId,
                    e.Name,
                    e.CurrentPosition,
                    e.Salary,
                    e.DepartmentId
                })
                .ToListAsync();

            return Ok(empleados);
        }

        /// <summary>
        /// Obtiene los detalles de un empleado específico a partir de su ID.
        /// 
        /// Este endpoint busca un empleado en la base de datos por su identificador único.
        /// </summary>
        /// <param name="id">
        /// Identificador del empleado que se desea consultar.
        /// </param>
        /// <returns>
        /// - Retorna un objeto JSON con los detalles del empleado si se encuentra.
        /// - Si el empleado no existe, retorna un código 404 Not Found.
        /// </returns>
        [Authorize(Roles = "Admin")]
        [HttpGet("api/employees/{id}")]
        public async Task<ActionResult<object>> GetEmployeeById(int id)
        {
            var employee = await _context.Employees
                .Where(e => e.EmployeeId == id)
                .Select(e => new
                {
                    e.EmployeeId,
                    e.Name,
                    e.CurrentPosition,
                    e.Salary,
                    e.DepartmentId
                })
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                return NotFound(); // 404 si no existe el empleado
            }

            return Ok(employee); // 200 OK con los datos del empleado
        }

        /// <summary>
        /// Actualiza los datos de un empleado existente identificado por su ID.
        /// 
        /// Este endpoint recibe un objeto con la información actualizada y modifica el registro correspondiente en la base de datos.
        /// </summary>
        /// <param name="id">
        /// Identificador del empleado que se desea actualizar.
        /// </param>
        /// <param name="dto">
        /// Objeto que contiene los nuevos datos del empleado.
        /// </param>
        /// <returns>
        /// - Retorna un código 204 No Content si la actualización fue exitosa.
        /// - Retorna 400 Bad Request si el ID de la URL no coincide con el ID del empleado en el cuerpo.
        /// - Retorna 404 Not Found si el empleado con el ID dado no existe.
        /// </returns>
        [Authorize(Roles = "Admin")]
        [HttpPut("api/employees/{id}")]
        public async Task<IActionResult> PutEmployee(int id, UpdateEmployeeDto dto)
        {
            if (id != dto.EmployeeId)
            {
                return BadRequest("El ID en la URL no coincide con el ID en el cuerpo de la solicitud.");
            }

            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound(); // No se encontró el empleado
            }

            // Actualizar campos con los datos del DTO
            employee.Name = dto.Name;
            employee.CurrentPosition = dto.CurrentPosition;
            employee.Salary = dto.Salary;
            employee.DepartmentId = dto.DepartmentId;

            // Guardar cambios
            await _context.SaveChangesAsync();

            return NoContent(); // 204: Actualización exitosa sin contenido para retornar
        }

        // DELETE: /api/employees/{id}
        // Elimina un empleado específico según su ID.
        [Authorize(Roles = "Admin")]
        [HttpDelete("api/employees/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            // Buscar el empleado en la base de datos por su ID
            var employee = await _context.Employees.FindAsync(id);

            // Si no se encuentra el empleado, devolver un NotFound (404)
            if (employee == null)
            {
                return NotFound();
            }

            // Eliminar el empleado del contexto
            _context.Employees.Remove(employee);

            // Guardar los cambios en la base de datos
            await _context.SaveChangesAsync();

            // Retornar NoContent (204) indicando que la eliminación fue exitosa sin contenido en la respuesta
            return NoContent();
        }

        /// <summary>
        /// Crea un nuevo departamento.
        /// 
        /// Este endpoint es necesario porque un empleado debe estar asignado a un departamento.
        /// Por lo tanto, se debe crear al menos un departamento antes de poder registrar empleados.
        /// 
        /// Retorna un listado de los primeros 200 departamentos registrados, incluyendo el nuevo.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("api/departments")]
        public async Task<ActionResult<IEnumerable<object>>> PostDepartment(CreateDepartmentDto dto)
        {
            var department = new Department
            {
                Name = dto.Name
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var departamentos = await _context.Departments
                .Select(d => new
                {
                    d.DepartmentId,
                    d.Name
                })
                .Take(200)
                .ToListAsync();

            return Ok(departamentos);
        }

        /// <summary>
        /// Endpoint que implementa el punto 3 de la Section 4:
        /// "Write a LINQ query using EF Core to fetch all employees who are part of a
        /// specific department and are working on at least one project."
        /// 
        /// Este método retorna todos los empleados que pertenecen a un departamento 
        /// específico y que están asignados al menos a un proyecto.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("employees/{departmentId}/with-projects")]
        public async Task<ActionResult<IEnumerable<object>>> GetEmployeesByDepartmentWithProjects(int departmentId)
        {
            var employees = await _context.Employees
                .Where(e => e.DepartmentId == departmentId && e.EmployeeProjects.Any())
                .Select(e => new
                {
                    e.EmployeeId,
                    e.Name,
                    e.Salary,
                    e.CurrentPosition,
                    e.DepartmentId,
                    Projects = e.EmployeeProjects.Select(ep => new
                    {
                        ep.Project.ProjectId,
                        ep.Project.Name
                    })
                })
                .ToListAsync();

            return Ok(employees);
        }
      
    }
}
