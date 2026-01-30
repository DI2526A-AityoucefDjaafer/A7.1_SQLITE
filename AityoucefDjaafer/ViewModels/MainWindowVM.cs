using AityoucefDjaafer.Models;
using AityoucefDjaafer.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AityoucefDjaafer.ViewModels
{
    public partial class MainWindowVM : ObservableObject
    {
        string nombreBBDD = "biblioteca.db";

        [ObservableProperty]
        private ObservableCollection<Libro> _listaLibros;

        [ObservableProperty]
        private ObservableCollection<Autor> _listaAutores;

        public MainWindowVM()
        {
            DataRepository.CrearBaseDatos(nombreBBDD);

            ListaLibros = DataRepository.ObtenerListaLibros(nombreBBDD);
            ListaAutores = DataRepository.ObtenerListaAutores(nombreBBDD);
        }

    }
}
