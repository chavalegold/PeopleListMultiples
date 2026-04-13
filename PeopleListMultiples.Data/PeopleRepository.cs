using Microsoft.Data.SqlClient;

namespace PeopleListMultiples.Data
{
    public class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
    }

    public class PeopleRepository
    {
        private string _connectionString;

        public PeopleRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Person> GetAllPeople()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM People";

            List<Person> people = new List<Person>();
            conn.Open();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                people.Add(new Person
                {
                    Id = (int)reader["Id"],
                    FirstName = (string)reader["FirstName"],
                    LastName = (string)reader["LastName"],
                    Age = (int)reader["Age"]
                });
            }
            conn.Close();
            return people;
        }

        public void AddMultiplePeople(List<Person> people)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"INSERT INTO People(FirstName, LastName, Age)
                                VALUES(@firstName, @lastName, @age)";

            conn.Open();
            foreach (Person p in people)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@firstName", p.FirstName);
                cmd.Parameters.AddWithValue("@lastName", p.LastName);
                cmd.Parameters.AddWithValue("@age", p.Age);

                cmd.ExecuteNonQuery();
            }

            conn.Close();
        }

        public void DeleteMultiplePeople(List<int> people)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            List<string> parameters = new List<string>();
            conn.Open();
            foreach (int p in people)
            {
                parameters.Add($"@id{p}");
                cmd.Parameters.AddWithValue($"@id{p}", p);
            }

            cmd.CommandText = $@"DELETE FROM People WHERE Id IN ({string.Join(",", parameters)})";
            

            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}
