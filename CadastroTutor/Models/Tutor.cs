namespace CadastroTutor.Models
{
    public class Tutor
    {
        public string NomeTutor { get; set; }

        public int IdadeTutor { get; set; }

        public string email { get; set; }

        public string Telefone { get; set; }

        public static List<Tutor> Lista
        {
            get
            {

                var lista = new List<Tutor>
                {
                    new() { NomeTutor = "Ronaldo" , IdadeTutor = 30, email = "ronaldo01@gmail.com", Telefone = "15 97564-7458"},
                    new() { NomeTutor = "Tiago" , IdadeTutor = 28, email = "Tiago03@gmail.com", Telefone = "11 98467-5874"},
                    new() { NomeTutor = "Calor" , IdadeTutor = 35, email = "carlos02@gmail.com", Telefone = "15 98472-5873"},
                    new() { NomeTutor = "Maria" , IdadeTutor = 25, email = "maria@gmail.com", Telefone = "15 92343-5343"}
                };

                return lista;
            }
        }
    }
}
