using AityoucefDjaafer.Models;
using AityoucefDjaafer.ViewModels;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AityoucefDjaafer.Services
{
    public static class DataRepository
    {
        public static void CrearBaseDatos(string nombreBBDD)
        {

            if (!File.Exists(nombreBBDD))
            {
                using (var conexion = new SqliteConnection($"Data Source={nombreBBDD}"))
                {
                    conexion.Open();
                    using (var comando = conexion.CreateCommand())
                    {
                        comando.CommandText = @"CREATE TABLE IF NOT EXISTS libros (
                                                id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                titulo VARCHAR(100) NOT NULL,
                                                autor VARCHAR(100) NOT NULL
                                                )";
                        comando.ExecuteNonQuery();

                        comando.CommandText = @"CREATE TABLE IF NOT EXISTS autores (
                                                cod INTEGER PRIMARY KEY AUTOINCREMENT,
                                                nombre VARCHAR(100) NOT NULL
                                                )";
                        comando.ExecuteNonQuery();

                        comando.CommandText = @"INSERT INTO libros (titulo, autor) VALUES 
                                                ('Cien años de soledad', 'Gabriel García Márquez'),
                                                ('La casa de los espíritus', 'Isabel Allende'),
                                                ('La ciudad y los perros', 'Mario Vargas Llosa'
                                                )";
                        comando.ExecuteNonQuery();


                        comando.CommandText = @"INSERT INTO autores (nombre) VALUES 
                                                ('Gabriel García Márquez'),
                                                ('Isabel Allende'),
                                                ('Mario Vargas Llosa'
                                                )";
                        comando.ExecuteNonQuery();


                    }
                }
            }
        }

        public static ObservableCollection<Libro> ObtenerListaLibros(string nombreBBDD)
        {
            var lista = new ObservableCollection<Libro>();

            if (!File.Exists(nombreBBDD))
                return lista;

            using (var conexion = new SqliteConnection($"Data Source={nombreBBDD}"))
            {
                conexion.Open();
                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "SELECT id, titulo, autor FROM libros;";
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var libro = new Libro
                            {
                                Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                                Titulo = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                Autor = reader.IsDBNull(2) ? string.Empty : reader.GetString(2)
                            };
                            lista.Add(libro);
                        }
                    }
                }
            }

            return lista;
        }
        public static ObservableCollection<Autor> ObtenerListaAutores(string nombreBBDD)
        {
            var lista = new ObservableCollection<Autor>();

            if (!File.Exists(nombreBBDD))
                return lista;

            using (var conexion = new SqliteConnection($"Data Source={nombreBBDD}"))
            {
                conexion.Open();
                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "SELECT cod, nombre FROM autores;";
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var autor = new Autor
                            {
                                Cod = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                                Nombre = reader.IsDBNull(1) ? string.Empty : reader.GetString(1)
                            };
                            lista.Add(autor);
                        }
                    }
                }
            }

            return lista;
        }
        public static void InsertarLibro(string nombreBBDD, string titulo, string autor)
        {
            if (!File.Exists(nombreBBDD))
                CrearBaseDatos(nombreBBDD);

            using (var conexion = new SqliteConnection($"Data Source={nombreBBDD}"))
            {
                conexion.Open();
                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "INSERT INTO libros (titulo, autor) VALUES (@titulo, @autor);";
                    comando.Parameters.AddWithValue("@titulo", titulo ?? string.Empty);
                    comando.Parameters.AddWithValue("@autor", autor ?? string.Empty);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public static void ActualizarLibro(string nombreBBDD, Libro libro)
        {

            if (!File.Exists(nombreBBDD))
                CrearBaseDatos(nombreBBDD);

            using (var conexion = new SqliteConnection($"Data Source={nombreBBDD}"))
            {
                conexion.Open();
                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "UPDATE libros SET titulo = @titulo, autor = @autor WHERE id = @id;";
                    comando.Parameters.AddWithValue("@titulo", libro.Titulo ?? string.Empty);
                    comando.Parameters.AddWithValue("@autor", libro.Autor ?? string.Empty);
                    comando.Parameters.AddWithValue("@id", libro.Id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public static void InsertarAutor(string nombreBBDD, string nombre)
        {
            if (!File.Exists(nombreBBDD))
                CrearBaseDatos(nombreBBDD);

            using (var conexion = new SqliteConnection($"Data Source={nombreBBDD}"))
            {
                conexion.Open();
                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "INSERT INTO autores (nombre) VALUES (@nombre);";
                    comando.Parameters.AddWithValue("@nombre", nombre ?? string.Empty);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public static void ActualizarAutor(string nombreBBDD, Autor autor)
        {
            if (!File.Exists(nombreBBDD))
                CrearBaseDatos(nombreBBDD);

            using (var conexion = new SqliteConnection($"Data Source={nombreBBDD}"))
            {
                conexion.Open();
                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "UPDATE autores SET nombre = @nombre WHERE cod = @cod;";
                    comando.Parameters.AddWithValue("@nombre", autor.Nombre ?? string.Empty);
                    comando.Parameters.AddWithValue("@cod", autor.Cod);
                    comando.ExecuteNonQuery();
                }
            }
        }
        public static void BorrarLibro(string nombreBBDD, int id)
        {
            if (!File.Exists(nombreBBDD))
               CrearBaseDatos(nombreBBDD);

            using (var conexion = new SqliteConnection($"Data Source={nombreBBDD}"))
            {
                conexion.Open();
                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "DELETE FROM libros WHERE id = @id;";
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public static void BorrarAutor(string nombreBBDD, int cod)
        {
            if (!File.Exists(nombreBBDD))
                CrearBaseDatos(nombreBBDD);

            using (var conexion = new SqliteConnection($"Data Source={nombreBBDD}"))
            {
                conexion.Open();
                using (var comando = conexion.CreateCommand())
                {
                    comando.CommandText = "DELETE FROM autores WHERE cod = @cod;";
                    comando.Parameters.AddWithValue("@cod", cod);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}