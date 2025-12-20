using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoExamAttempt_2.Models;
using DemoExamAttempt_2;
using System.Windows;


namespace DemoExamAttempt_2
{
    public class Crud
    {
        public static User Auth(string username, string password)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    string sql = @"select id_user, id_role, surname, name, last_name from users where login = @username and password = @password";
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("username", username);
                    cmd.Parameters.AddWithValue("password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = reader.GetInt32(0),
                                RoleId = reader.GetInt32(1),
                                Surname = reader.GetString(2),
                                Name = reader.GetString(3),
                                LastName = reader.GetString(4),
                            };
                        }
                    }
                    conn.Close();
                }
            } catch(Exception ex) {
                //MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return null;
        }

        public static List<Good> GetGoods()
        {
            try
            {
                List<Good> goods = new List<Good>();

                using (var conn = Db.GetConnection())
                {
                    string sql = @"select g.id_good, g.article, g.id_label, l.label, 
                                   g.unit_of_measure, g.price, g.id_provider, p.provider,
                                   g.id_fabric, f.fabric, g.id_category, c.category, g.discount, 
                                   g.count, g.description, g.photo
                                   from goods g 
                                   join labels l on g.id_label = l.id_label
                                   join providers p on g.id_provider = p.id_provider
                                   join fabrics f on g.id_fabric = f.id_fabric
                                   join categories c on g.id_category = c.id_category";
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            goods.Add(new Good
                            {
                                Id = reader.GetInt32(0),
                                Article = reader.GetString(1),
                                IdLabel = reader.GetInt32(2),
                                Label = reader.GetString(3),
                                UnitOfMeasure = reader.GetString(4),
                                Price = reader.IsDBNull(5) ? 0f: reader.GetDouble(5),
                                IdProvider = reader.GetInt32(6),
                                Provider = reader.GetString(7),
                                IdFabric = reader.GetInt32(8),
                                Fabric = reader.GetString(9),
                                IdCategory = reader.GetInt32(10),
                                Category = reader.GetString(11),
                                Discount = reader.GetInt32(12),
                                Count = reader.GetInt32(13),
                                Description = reader.GetString(14),
                                Photo = reader.IsDBNull(15) ? null : reader.GetString(15)
                            });
                        }
                        return goods;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return null;
        }
    }
}
