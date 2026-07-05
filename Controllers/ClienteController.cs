using Microsoft.EntityFrameworkCore;
using GestionClientes.Data;
using GestionClientes.Models;

namespace GestionClientes.Controllers
{
    public class ClienteController
    {
        // PARTE A: Transferir Saldo con Transacción
        public async Task<string> TransferirSaldo(int idOrigen, int idDestino, decimal monto)
        {
            using var context = new AppDbContext();
            // Iniciamos la transacción explícita
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                // Buscar clientes con LINQ
                var origen = await context.Clientes.FindAsync(idOrigen);
                if (origen == null) throw new Exception("El cliente de origen no existe.");

                if (origen.Saldo < monto) throw new Exception("Saldo insuficiente en el cliente de origen.");

                var destino = await context.Clientes.FindAsync(idDestino);
                if (destino == null) throw new Exception("El cliente de destino no existe.");

                // Realizar operaciones
                origen.Saldo -= monto;
                destino.Saldo += monto;

                // Guardar cambios en la base de datos
                await context.SaveChangesAsync();

                // Confirmar transacción
                await transaction.CommitAsync();

                return $"✅ ÉXITO: Se transfirieron {monto:C} de {origen.Nombre} a {destino.Nombre}.";
            }
            catch (Exception ex)
            {
                // Si algo falla, revertir transacción
                await transaction.RollbackAsync();
                return $"❌ ERROR (Transacción revertida): {ex.Message}";
            }
        }

        // PARTE B: Eliminar Cliente con Transacción
        public async Task<string> EliminarCliente(int idCliente)
        {
            using var context = new AppDbContext();
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var cliente = await context.Clientes.FindAsync(idCliente);
                if (cliente == null) throw new Exception("El cliente no existe.");

                if (cliente.Saldo != 0)
                    throw new Exception($"No se puede eliminar. El cliente {cliente.Nombre} tiene un saldo de {cliente.Saldo:C}.");

                // Eliminar registro
                context.Clientes.Remove(cliente);
                await context.SaveChangesAsync();

                // Confirmar transacción
                await transaction.CommitAsync();

                return $"✅ ÉXITO: El cliente {cliente.Nombre} ha sido eliminado correctamente.";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return $"❌ ERROR (Transacción revertida): {ex.Message}";
            }
        }

        // Método auxiliar para recargar la vista
        public async Task<List<Cliente>> ObtenerClientesAsync()
        {
            using var context = new AppDbContext();
            return await context.Clientes.ToListAsync();
        }
    }
}