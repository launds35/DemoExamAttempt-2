using DemoExamAttempt_2;
using DemoExamAttempt_2.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        public static List<ComboBoxItems> GetItems(string tableName, string columnName)
        {
            try
            {
                List<ComboBoxItems> items = new List<ComboBoxItems>();
                using (var conn = Db.GetConnection())
                {
                    string sql = $"select id_{columnName}, {columnName} from {tableName}";
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        while (reader.Read())
                        {
                            items.Add(new ComboBoxItems
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            });
                        }
                        return items;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
        }

        public static bool AddGood(Good good)
        {
            try
            {

                using (var conn = Db.GetConnection())
                {
                    string sql = @"INSERT INTO goods (
                                   id_good, article, id_category, id_label, 
                                   description, id_fabric, id_provider, price,
                                   unit_of_measure, count, discount, photo)
                                   VALUES (@id_good, @article, @id_category, @id_label, 
                                   @description, @id_fabric, @id_provider, @price,
                                   @unit_of_measure, @count, @discount, @photo)";

                    conn.Open();

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id_good", good.Id);
                    cmd.Parameters.AddWithValue("@article", good.Article);
                    cmd.Parameters.AddWithValue("@id_label", good.IdLabel);
                    cmd.Parameters.AddWithValue("@unit_of_measure", good.UnitOfMeasure);
                    cmd.Parameters.AddWithValue("@price", good.Price);
                    cmd.Parameters.AddWithValue("@id_provider", good.IdProvider);
                    cmd.Parameters.AddWithValue("@id_fabric", good.IdFabric);
                    cmd.Parameters.AddWithValue("@id_category", good.IdCategory);
                    cmd.Parameters.AddWithValue("@discount", good.Discount);
                    cmd.Parameters.AddWithValue("@count", good.Count);
                    cmd.Parameters.AddWithValue("@description", good.Description);
                    if (string.IsNullOrEmpty(good.Photo))
                    {
                        cmd.Parameters.AddWithValue("@photo", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@photo", good.Photo);
                    }
                    int row_affected = cmd.ExecuteNonQuery();

                    return row_affected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка добавления записи", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return false;
        }
        public static bool DeleteGood(int id)
        {
            try
            {

                using (var conn = Db.GetConnection())
                {
                    string sql = @"Delete from goods where id_good = @id_good";

                    conn.Open();

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id_good", id);
                    int row_affected = cmd.ExecuteNonQuery();

                    return row_affected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка удаления записи", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return false;
        }

        public static int GetMaxId()
        {
            try
            {

                using (var conn = Db.GetConnection())
                {
                    string sql = @"SELECT MAX(id_good) FROM goods;";

                    conn.Open();

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        if (reader.Read())
                        {
                            return reader.GetInt32(0);
                        }
                    }
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка получения ID", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return -1;
        }

        public static bool EditGood(Good good)
        {
            try
            {

                using (var conn = Db.GetConnection())
                {
                    //string sql = 
                    //    @"update goods set 
                    //    article = @article, id_label = @id_label, 
                    //    unit_of_measure = @unit_of_measure, price = @price, 
                    //    id_provider = @id_provider, id_fabric = @id_fabric, 
                    //    id_category = @id_category, discount = @discount, 
                    //    count = @count, 
                    //    description = @description, photo = @photo 
                    //    where id_good = @id_good;";
                    string sql = @"UPDATE goods 
                                   SET article = @newArticle, id_category = @id_category, id_label = @id_label, 
                                   description = @description, id_fabric = @id_fabric, id_provider = @id_provider, price = @price,
                                   unit_of_measure = @unit_of_measure, count = @count, discount = @discount, photo = @photo
                                   WHERE id_good = @id_good";
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id_good", good.Id);
                    cmd.Parameters.AddWithValue("@newArticle", good.Article);
                    cmd.Parameters.AddWithValue("@id_label", good.IdLabel);
                    cmd.Parameters.AddWithValue("@unit_of_measure", good.UnitOfMeasure);
                    cmd.Parameters.AddWithValue("@price", good.Price);
                    cmd.Parameters.AddWithValue("@id_provider", good.IdProvider);
                    cmd.Parameters.AddWithValue("@id_fabric", good.IdFabric);
                    cmd.Parameters.AddWithValue("@id_category", good.IdCategory);
                    cmd.Parameters.AddWithValue("@discount", good.Discount);
                    cmd.Parameters.AddWithValue("@count", good.Count);
                    cmd.Parameters.AddWithValue("@description", good.Description);

                    if (string.IsNullOrEmpty(good.Photo))
                    {
                        cmd.Parameters.AddWithValue("@photo", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@photo", good.Photo);
                    }

                    int row_affected = cmd.ExecuteNonQuery();

                    return row_affected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка добавления записи", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            return false;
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
