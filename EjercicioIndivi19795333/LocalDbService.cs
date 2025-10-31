using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace EjercicioIndivi19795333
{

 

    public class LocalDbService
    {
        private SQLiteAsyncConnection _connection;
        private const string DbName = "RectangulosDb.db3";

       
        private readonly Task _initializer;

        public LocalDbService()
        {
            
            _initializer = Init();
        }

     
        private async Task Init()
        {
            if (_connection is not null)
                return;

            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                DbName);

            _connection = new SQLiteAsyncConnection(dbPath);

            // Usamos await para asegurar que la tabla se cree antes de que el Init termine
            await _connection.CreateTableAsync<Rectangulo>();
        }

      
        public async Task<int> Create(Rectangulo rectangulo)
        {
            await _initializer;
            return await _connection.InsertAsync(rectangulo);
        }

     
        public async Task<List<Rectangulo>> GetRectangulos()
        {
            await _initializer;
            return await _connection.Table<Rectangulo>().ToListAsync();
        }

        
        public async Task<int> Update(Rectangulo rectangulo)
        {
            await _initializer;
            return await _connection.UpdateAsync(rectangulo);
        }

        public async Task<int> Delete(Rectangulo rectangulo)
        {
            await _initializer;
            return await _connection.DeleteAsync(rectangulo);
        }
    }
}
