using Microsoft.Data.SqlClient;
using sqldatabase.Models;
using System.Data;

namespace sqldatabase.Repository
{
    public class StudentRepository
    {
        private readonly string _connection;

        public StudentRepository(IConfiguration config)
        {
            _connection = config.GetConnectionString("DefaultConnection");
        }

     
        public List<Student> GetAll()
        {
            List<Student> list = new();

            using SqlConnection con = new SqlConnection(_connection);
            con.Open();

            using SqlCommand cmd = new SqlCommand("GetAllStudents", con);
            cmd.CommandType = CommandType.StoredProcedure;
            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new Student
                {
                    StudentID = Convert.ToInt32(dr["StudentID"]),
                    FirstName = dr["FirstName"].ToString(),
                    LastName = dr["LastName"].ToString(),
                    Age = Convert.ToInt32(dr["Age"])
                });
            }

            return list;
        }

   
        public int Insert(Student s)
        {
            using SqlConnection con = new SqlConnection(_connection);
            con.Open();

            using SqlCommand cmd = new SqlCommand("InsertStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FirstName", s.FirstName);
            cmd.Parameters.AddWithValue("@LastName", s.LastName);
            cmd.Parameters.AddWithValue("@Age", s.Age);

            SqlParameter outputParam = new SqlParameter("@NewStudentID", SqlDbType.Int);
            outputParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(outputParam);

            cmd.ExecuteNonQuery();

            return (int)outputParam.Value;
        }

      
        public int Update(Student s)
        {
            using SqlConnection con = new SqlConnection(_connection);
            con.Open();

            using SqlCommand cmd = new SqlCommand("UpdateStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StudentID", s.StudentID);
            cmd.Parameters.AddWithValue("@FirstName", s.FirstName);
            cmd.Parameters.AddWithValue("@LastName", s.LastName);
            cmd.Parameters.AddWithValue("@Age", s.Age);

            return cmd.ExecuteNonQuery();
        }

       
        public int Delete(int id)
        {
            using SqlConnection con = new SqlConnection(_connection);
            con.Open();

            using SqlCommand cmd = new SqlCommand("DeleteStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StudentID", id);

            return cmd.ExecuteNonQuery();
        }

        public DataSet GetDataSet()
        {
            using SqlConnection con = new SqlConnection(_connection);
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Students");
            return ds;
        }

        public void UpdateDataSet(DataSet ds)
        {
            using SqlConnection con = new SqlConnection(_connection);
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", con);
            SqlCommandBuilder cb = new SqlCommandBuilder(da);
            da.Update(ds, "Students");
        }

        public DataView FilterByAge(DataSet ds, int age)
        {
            DataView dv = new DataView(ds.Tables["Students"]);
            dv.RowFilter = $"Age = {age}";
            return dv;
        }

        public Student GetStudentByID(int id)
        {
            using SqlConnection con = new SqlConnection(_connection);
            con.Open();

            using SqlCommand cmd = new SqlCommand("GetStudentByID", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@StudentID", id);

            using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Student
                {
                    StudentID = id,
                    FirstName = dr["FirstName"].ToString(),
                    LastName = dr["LastName"].ToString(),
                    Age = Convert.ToInt32(dr["Age"])
                };
            }
            return null;
        }

        public void InsertMultipleStudents(List<Student> students)
        {
            using SqlConnection con = new SqlConnection(_connection);
            con.Open();

            using SqlTransaction transaction = con.BeginTransaction();

            try
            {
                foreach (var student in students)
                {
                    using SqlCommand cmd = new SqlCommand("InsertStudent", con, transaction);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FirstName", student.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", student.LastName);
                    cmd.Parameters.AddWithValue("@Age", student.Age);

                    SqlParameter outputParam = new SqlParameter("@NewStudentID", SqlDbType.Int);
                    outputParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outputParam);

                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
