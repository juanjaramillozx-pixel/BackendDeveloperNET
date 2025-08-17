using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using NetArchTest.Rules;
using Xunit;
using System.Linq;

namespace BackendDeveloperNET
{
    public class ArquitecturaApiTests
    {
        // Método principal para ejecutar todas las pruebas
        [Fact]
        public void EjecutarPruebasDeArquitectura()
        {
            bool pruebasExitosas = true;

            pruebasExitosas &= ValidarNombresMetodosControladores();
            pruebasExitosas &= ValidarMetodosHTTP();
            pruebasExitosas &= ValidarDependenciasControladores();
            pruebasExitosas &= ValidarRutasMetodos();
            pruebasExitosas &= ValidarFormatoRespuestas();
            pruebasExitosas &= ValidarControladoresSinLogicaDeNegocio();

            Assert.True(pruebasExitosas, "Algunas pruebas de arquitectura no fueron exitosas.");
        }

        // Valida que los controladores sigan la convención de nombre y namespace
        [Fact]
        public void Controladores_Deben_Terminar_Con_Controller_Y_Estar_En_El_Namespace_Correcto()
        {
            var resultado = Types.InAssembly(typeof(Program).Assembly)
                .That()
                .HaveNameEndingWith("Controller")
                .Should()
                .ResideInNamespace("BackendDeveloperNET.Api.Controllers")
                .GetResult();

            Assert.True(resultado.IsSuccessful, "Todos los controladores deben terminar en 'Controller' y estar en el namespace correcto.");
        }

        // Valida que los controladores no dependan directamente de Infraestructura
        [Fact]
        public void Controladores_No_Deben_Depender_De_Infraestructura()
        {
            var resultado = Types.InAssembly(typeof(Program).Assembly)
                .That()
                .HaveNameEndingWith("Controller")
                .ShouldNot()
                .HaveDependencyOn("BackendDeveloperNET.Infraestructura")
                .GetResult();

            Assert.True(resultado.IsSuccessful, "Los controladores no deben depender directamente de la Infraestructura.");
        }

        // Obtiene los controladores del proyecto
        public List<Type> ObtenerControladores()
        {
            return Assembly.GetExecutingAssembly().GetTypes()
                           .Where(t => t.IsSubclassOf(typeof(ControllerBase)))
                           .ToList();
        }

        // Valida que los métodos de los controladores sigan las convenciones de nombre
        public bool ValidarNombresMetodosControladores()
        {
            bool metodoCorrecto = true;
            var controladores = ObtenerControladores();

            foreach (var controlador in controladores)
            {
                var metodos = ObtenerMetodos(controlador);
                foreach (var metodo in metodos)
                {
                    if (!metodo.Name.StartsWith("Get") &&
                        !metodo.Name.StartsWith("Post") &&
                        !metodo.Name.StartsWith("Put") &&
                        !metodo.Name.StartsWith("Delete"))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"⚠️ Método no sigue convención en controlador: {controlador.Name}, método: {metodo.Name}");
                        metodoCorrecto = false;
                    }
                }
            }

            return metodoCorrecto;
        }

        // Valida que los controladores tengan los métodos HTTP adecuados
        public bool ValidarMetodosHTTP()
        {
            bool metodoHttpValido = true;
            var controladores = ObtenerControladores();

            foreach (var controlador in controladores)
            {
                var metodos = ObtenerMetodos(controlador);
                var tieneGet = metodos.Any(m => m.Name.StartsWith("Get"));
                var tienePost = metodos.Any(m => m.Name.StartsWith("Post"));
                var tienePut = metodos.Any(m => m.Name.StartsWith("Put"));
                var tieneDelete = metodos.Any(m => m.Name.StartsWith("Delete"));

                if (!tieneGet || !tienePost || !tienePut || !tieneDelete)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"❌ Controlador {controlador.Name} no tiene todos los métodos HTTP necesarios.");
                    metodoHttpValido = false;
                }
            }
            return metodoHttpValido;
        }
        // Valida que los métodos de los controladores tengan rutas definidas
        public bool ValidarRutasMetodos()
        {
            bool rutasValidas = true;
            var controladores = ObtenerControladores();

            foreach (var controlador in controladores)
            {
                var metodos = ObtenerMetodos(controlador);
                foreach (var metodo in metodos)
                {
                    if (string.IsNullOrEmpty(metodo.GetCustomAttribute<RouteAttribute>()?.Template))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"❌ Método {metodo.Name} en controlador {controlador.Name} no tiene ruta definida.");
                        rutasValidas = false;
                    }
                }
            }

            return rutasValidas;
        }

        // Valida que los métodos de los controladores devuelvan respuestas con un formato estándar
        public bool ValidarFormatoRespuestas()
        {
            bool respuestasValidas = true;
            var controladores = ObtenerControladores();

            foreach (var controlador in controladores)
            {
                var metodos = ObtenerMetodos(controlador);
                foreach (var metodo in metodos)
                {
                    var tipoRespuesta = metodo.ReturnType;
                    if (tipoRespuesta != typeof(ActionResult) && tipoRespuesta != typeof(Task<ActionResult>))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"❌ Método {metodo.Name} en controlador {controlador.Name} no devuelve un formato estándar de respuesta.");
                        respuestasValidas = false;
                    }
                }
            }

            return respuestasValidas;
        }

        // Valida que los controladores no contengan lógica de negocio
        public bool ValidarControladoresSinLogicaDeNegocio()
        {
            bool sinLogicaDeNegocio = true;
            var controladores = ObtenerControladores();

            foreach (var controlador in controladores)
            {
                var metodos = ObtenerMetodos(controlador);
                foreach (var metodo in metodos)
                {
                    if (metodo.GetMethodBody() != null && metodo.GetMethodBody().GetILAsByteArray().Any())
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"❌ El controlador {controlador.Name} tiene lógica de negocio en el método {metodo.Name}");
                        sinLogicaDeNegocio = false;
                    }
                }
            }

            return sinLogicaDeNegocio;
        }

        public List<MethodInfo> ObtenerMetodos(Type controlador)
        {
            return controlador.GetMethods(BindingFlags.Instance | BindingFlags.Public)
                              .Where(m => m.DeclaringType == controlador)
                              .ToList();
        }
        public bool ValidarDependenciasControladores()
        {
            bool dependenciasCorrectas = true;
            var controladores = ObtenerControladores();

            foreach (var controlador in controladores)
            {
                var dependencias = controlador.GetConstructors()
                                              .SelectMany(c => c.GetParameters())
                                              .Select(p => p.ParameterType)
                                              .ToList();

                foreach (var dependencia in dependencias)
                {
                    if (dependencia.Namespace != null && dependencia.Namespace.Contains("Infraestructura"))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"❌ Controlador {controlador.Name} tiene una dependencia directa de Infraestructura.");
                        dependenciasCorrectas = false;
                    }
                }
            }

            return dependenciasCorrectas;
        }

    }
}
