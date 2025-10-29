using Microsoft.Data.SqlClient;

namespace HW_4_02_ListPeoplePost.Data

{
    public class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
    }

    public class PeopleDb
    {
        private readonly string _connectionString;

        public PeopleDb(string connectionString)
        {
            _connectionString = connectionString; 
        }

        public void AddMultiple(List<Person> people)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();


            cmd.CommandText = "INSERT INTO People " +
                "VALUES (@firstName, @lastName, @age)";

            connection.Open();
            foreach (Person p in people)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@firstName", p.FirstName);
                cmd.Parameters.AddWithValue("@lastName", p.LastName);
                cmd.Parameters.AddWithValue("@age", p.Age);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Person> GetAll()
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();

            cmd.CommandText = "SELECT * FROM People";
            connection.Open();

            List<Person> people = new();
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

            return people;
        }

        public void DeleteMultiple(List<int> ids)
        {
            using var connection = new SqlConnection(_connectionString);

            List<string> parameters = new();
            for(int i = 0; i < ids.Count; i++)
            {
                parameters.Add($"{ids[i]}");
            }

            string sql = $"DELETE FROM People WHERE Id IN ({string.Join(",", parameters)})";
            using var cmd = new SqlCommand(sql, connection);

            for(int i = 0; i < ids.Count; i++)
            {
                cmd.Parameters.AddWithValue($"@id{i}", ids[i]);
            }

            connection.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
