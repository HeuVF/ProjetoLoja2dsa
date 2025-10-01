//importa as bibliotecxas que serão utilizadas no projeto
using Microsoft.AspNetCore.Mvc;
using ProtoLoja2DSA.Repositorio;

//define o nome e onde a classe UsuarioController está localizada
//namespace ajuda a organizar o código e evitar conflitos
namespace ProtoLoja2DSA.Controllers
{
    //classe UsuarioController que está herdando da classe pai Controller
    public class UsuarioController : Controller
    {
        //declara a variável privada e somente leitura do tipo UsuarioRepositorio
        //instancia o _usuarioController para ser atribuído no construtore interagir com os dados
        private readonly UsuarioRepositorio _usuarioRepositorio;

        //define o construtor da clase UsuarioController
        //recebe a instancia de UsuarioRepositorio com parametros
        public UsuarioController(UsuarioRepositorio usuarioRepositorio)
        {
            //o construtor é chamdo quando uma nova instancia é criada
            _usuarioRepositorio = usuarioRepositorio;
        }
        //interface q representa o resultado da página
        public IActionResult Index()
        {
            return View();
        }
    }
}
