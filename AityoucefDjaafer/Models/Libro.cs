using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AityoucefDjaafer.Models
{
    public partial class Libro : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private string _titulo;

        [ObservableProperty]
        private string _autor;
        public Libro()
        {
            Id = 0;
            Titulo = string.Empty;
            Autor = string.Empty;
        }
    }
}
