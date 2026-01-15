using System;

namespace StudentApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var ctx = new SchoolContext())
            {
                // 1. Cria o banco de dados se não existir (O passo mágico do Code-First)
                ctx.Database.EnsureCreated();

                // 2. Cria um novo estudante
                var stud = new Student() { StudentName = "Bill Gates" };

                // 3. Adiciona o estudante ao contexto
                ctx.Students.Add(stud);

                // 4. Salva as mudanças no banco de dados
                ctx.SaveChanges();

                Console.WriteLine("Estudante adicionado com sucesso!");
                Console.ReadKey();
            }
        }
    }
}