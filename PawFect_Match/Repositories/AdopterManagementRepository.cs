
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class AdopterManagementRepository
    {
        public List<Adopter> GetAllAdopters()
        {
            List<Adopter> adopters = new List<Adopter>();

            string query = @"
                SELECT AdopterID, UserID, FullName, Phone, Address,
                       PreferredAnimal, PreferredSize, HomeType,
                       HasYard, HasFencedYard, ActivityLevel,
                       HasOtherPets, OtherPetDetails,
                       HasChildren, ChildrenAgeGroup, ExperienceLevel
                FROM tbl_Adopters
                ORDER BY FullName ASC";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Adopter adopter = new Adopter();

                        adopter.AdopterID = Convert.ToInt32(reader["AdopterID"]);
                        adopter.UserID = Convert.ToInt32(reader["UserID"]);
                        adopter.FullName = reader["FullName"].ToString();
                        adopter.Phone = ReadOptional(reader, "Phone");
                        adopter.Address = ReadOptional(reader, "Address");

                        adopter.PreferredAnimal = reader["PreferredAnimal"].ToString();
                        adopter.PreferredSize = reader["PreferredSize"].ToString();
                        adopter.HomeType = reader["HomeType"].ToString();

                        adopter.HasYard = Convert.ToBoolean(reader["HasYard"]);
                        adopter.HasFencedYard = Convert.ToBoolean(reader["HasFencedYard"]);

                        adopter.ActivityLevel = reader["ActivityLevel"].ToString();

                        adopter.HasOtherPets = Convert.ToBoolean(reader["HasOtherPets"]);
                        adopter.OtherPetDetails = ReadOptional(reader, "OtherPetDetails");

                        adopter.HasChildren = Convert.ToBoolean(reader["HasChildren"]);
                        adopter.ChildrenAgeGroup = ReadOptional(reader, "ChildrenAgeGroup");

                        adopter.ExperienceLevel = reader["ExperienceLevel"].ToString();

                        adopters.Add(adopter);
                    }
                }
            }

            return adopters;
        }

        private string ReadOptional(SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value
                ? ""
                : reader[column].ToString();
        }
    }
}
