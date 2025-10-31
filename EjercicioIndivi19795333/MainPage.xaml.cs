using System.Collections.ObjectModel;
using System.Diagnostics;
using SQLite;

namespace EjercicioIndivi19795333
{

    public partial class MainPage : ContentPage
    {
        // Servicio de DB inyectado (debe ser readonly)
        private readonly LocalDbService _dbService;

        // Colección para la lista (ObservableCollection es ideal para MAUI)
        // Se inicializa la lista, que se enlazará una sola vez.
        private readonly ObservableCollection<Rectangulo> _rectangulos = new();

        // Objeto para manejar el elemento seleccionado (para editar o eliminar)
        private Rectangulo _rectanguloSeleccionado = new Rectangulo();

       
        public MainPage(LocalDbService dbService)
        {
            InitializeComponent();
            _dbService = dbService;

         // Enlazar la ObservableCollection a la ListView una sola vez
            RectangulosListView.ItemsSource = _rectangulos;

            // Cargar los datos al iniciar (READ)
            Task.Run(CargarRectangulos);
        }

       
        private async Task CargarRectangulos()
        {
           
            await Task.Run(async () =>
            {
                var lista = await _dbService.GetRectangulos();

             
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    _rectangulos.Clear();
                    foreach (var r in lista)
                    {
                        _rectangulos.Add(r);
                    }
                });
            });
        }

        // botón GUARDAR
        private async void OnSaveButton_Clicked(object sender, EventArgs e)
        {
            // 1. Validar y parsear los datos
            if (!double.TryParse(baseEntry.Text, out double baseValue) || baseValue <= 0 ||
                !double.TryParse(alturaEntry.Text, out double alturaValue) || alturaValue <= 0)
            {
                await DisplayAlert("Error de Entrada", "Ingresa valores numéricos válidos y positivos para Base y Altura.", "OK");
                return;
            }

            var rectangulo = new Rectangulo
            {
                Base = baseValue,
                Altura = alturaValue
              //calculamos aca
            };

            // 2. Ejecutar CREATE o UPDATE
            if (_rectanguloSeleccionado.Id != 0)
            {
               
                rectangulo.Id = _rectanguloSeleccionado.Id;
                await _dbService.Update(rectangulo);
                Debug.WriteLine($"Rectángulo actualizado: ID {rectangulo.Id}");
            }
            else
            {
                // CREATE: Si el ID es 0, crea un nuevo registro
                await _dbService.Create(rectangulo);
                Debug.WriteLine($"Nuevo Rectángulo creado: B={rectangulo.Base}, A={rectangulo.Altura}");
            }

            // 3. Limpiar y recargar la lista
            baseEntry.Text = alturaEntry.Text = string.Empty;

            _rectanguloSeleccionado = new Rectangulo();

            await CargarRectangulos();
        }

        //  seleccionar un elemento de la lista 
        private async void OnRectanguloSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Rectangulo rectangulo)
            {
                // Guarda el objeto seleccionado
                _rectanguloSeleccionado = rectangulo;

                // Muestra opciones de acción
                string action = await DisplayActionSheet("Acción", "Cancelar", null, "Editar", "Eliminar");

                switch (action)
                {
                    case "Editar":
                      
                        baseEntry.Text = rectangulo.Base.ToString();
                        alturaEntry.Text = rectangulo.Altura.ToString();
                        break;
                    case "Eliminar":
                   
                      
                            await _dbService.Delete(rectangulo);
                           
                            _rectanguloSeleccionado = new Rectangulo();
                            await CargarRectangulos(); // Recarga la lista
                      
                        break;
                }

            }
            // Deselecciona el ítem
            RectangulosListView.SelectedItem = null;
        }

    }
}


