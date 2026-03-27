using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.IO;

namespace papirgyujtes
{
    class Program
    {
        static void third(MySqlConnection conn)
        {
            Console.WriteLine("1. osztályos tanulók mikor és mennyi papírt adtak le?");
            Console.WriteLine();

            string sql_script = @"
                SELECT tanulok.nev, tanulok.osztaly, leadasok.idopont, leadasok.mennyiseg
                FROM tanulok
                JOIN leadasok ON leadasok.tanulo = tanulok.tazon
                WHERE tanulok.osztaly LIKE '1%';
                ";

            
            using (MySqlCommand cmd = new MySqlCommand(sql_script, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine($"{"Név",-20} {"Osztály",-10} {"Időpont",-20} {"Mennyiség",16}");
                Console.WriteLine(new string('-', 72));

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["nev"],-20} {reader["osztaly"],-10} {reader["idopont"],-20} {reader["mennyiseg"],10}");
                }
            }
            Console.WriteLine(new string('-', 72));
            Console.WriteLine();
        }

        static void forth(MySqlConnection conn)
        {
            Console.WriteLine("Az átvételre megjelölt napokon átlagosan mennyi papírt adtak le?");
            Console.WriteLine();

            string sql_script = @"
                SELECT leadasok.idopont, AVG(leadasok.mennyiseg) AS atlag
                FROM leadasok
                GROUP BY leadasok.idopont
                ORDER BY leadasok.idopont ASC;
                ";


            using (MySqlCommand cmd = new MySqlCommand(sql_script, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine($"{"Időpont",-30} {"Napi átlag",-20}");
                Console.WriteLine(new string('-', 72));

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["idopont"],-30} {reader["atlag"],-20}");
                }
            }
            Console.WriteLine(new string('-', 72));
            Console.WriteLine();
        }

        static void fifth(MySqlConnection conn)
        {
            Console.WriteLine("Mely osztályokból adtak le papírt 2016. október 28-án?");
            Console.WriteLine();

            string sql_script = @"
                SELECT tanulok.osztaly
                FROM tanulok
                JOIN leadasok ON leadasok.tanulo = tanulok.tazon
                WHERE leadasok.idopont = '2016-10-28'
                GROUP BY tanulok.osztaly
                ORDER BY tanulok.osztaly ASC;
                ";


            using (MySqlCommand cmd = new MySqlCommand(sql_script, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine($"{"Osztály",-20}");
                Console.WriteLine(new string('-', 72));

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["osztaly"],-20}");
                }
            }
            Console.WriteLine(new string('-', 72));
            Console.WriteLine();
        }

        static void sixth(MySqlConnection conn)
        {
            Console.WriteLine("Osztályonként hány mázsa papírt gyűjtöttek a tanulók?");
            Console.WriteLine();

            string sql_script = @"
                SELECT tanulok.osztaly, SUM(leadasok.mennyiseg) / 10000 AS mazsa
                FROM tanulok
                JOIN leadasok ON leadasok.tanulo = tanulok.tazon
                GROUP BY tanulok.osztaly
                ORDER BY mazsa DESC;
            ";

            // MySqlScript helyett MySqlCommand kell olvasáshoz
            using (MySqlCommand cmd = new MySqlCommand(sql_script, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine($"{"Osztály",-30} {"Mázsa",-20}");
                Console.WriteLine(new string('-', 72));

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["osztaly"],-30} {reader["mazsa"],-20}");
                }
            }
            Console.WriteLine(new string('-', 72));
            Console.WriteLine();
        }

        static void seventh(MySqlConnection conn)
        {
            Console.WriteLine("A legtöbb papírt gyűjtő 10 tanuló jutalomban részesül. Készítsen lekérdezést, amely \r\nmegadja ezen tanulók nevét, osztályát és azt, hogy mekkora mennyiségű papírt gyűjtöttek! \r\nAz eredményt rendezze a gyűjtött mennyiség szerint csökkenő rendbe!");
            Console.WriteLine();

            string sql_script = @"
                SELECT tanulok.nev, tanulok.osztaly, SUM(leadasok.mennyiseg) AS osszesen
                FROM tanulok
                JOIN leadasok ON leadasok.tanulo = tanulok.tazon
                GROUP BY tanulok.nev, tanulok.osztaly
                ORDER BY osszesen DESC
                LIMIT 10;
            ";

            // MySqlScript helyett MySqlCommand kell olvasáshoz
            using (MySqlCommand cmd = new MySqlCommand(sql_script, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine($"{"Név",-20} {"Osztály",-20} {"Összesen",-20}");
                Console.WriteLine(new string('-', 72));

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["nev"],-20} {reader["osztaly"],-20} {reader["osszesen"],-20}");
                }
            }
            Console.WriteLine(new string('-', 72));
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            string sql_kapcsolat = "server=localhost;user=root;password=mysql;database=papirgyujtes;";
            using (MySqlConnection conn = new MySqlConnection(sql_kapcsolat))
            {
                conn.Open();

                //3. feladat
                third(conn);
                //4. feladat
                forth(conn);
                //5. feladat
                fifth(conn);
                //6. feladat
                sixth(conn);
                //7. feldat
                seventh(conn);
            }
        }
    }
}