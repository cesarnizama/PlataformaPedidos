using Application.Dtos;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using E = Domain.Entities;

namespace Infrastructure.Repositories
{
    public class CustomerRepositoryDapper : ICustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepositoryDapper(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<int> CreateAsync(E.Cliente cliente)
        {
            await using var conn = new SqlConnection(_connectionString);
            var sql = @"
            INSERT INTO dbo.tbl_cliente(
                TipoDocumento, NomCliente, Nro_Documento, UsuarioReg, FechaRegistro
            )
            OUTPUT INSERTED.IdCliente
            VALUES (
                @TipoDocumento, @NomCliente, @Nro_Documento, @UsuarioReg, @FechaRegistro
            );";

            return await conn.ExecuteScalarAsync<int>(sql, new
            {
                TipoDocumento = cliente.TipoDocumento,
                NomCliente = cliente.NomCliente,
                Nro_Documento = cliente.Nro_Documento,
                UsuarioReg = cliente.UsuarioReg,
                FechaRegistro = DateTime.UtcNow
            });
        }
        public async Task<CustomerResponse?> GetByDocumentoAsync(string nroDocumento,string tipoDoc)
        {
            const string sql = @"
                SELECT IdCliente, TipoDocumento, NomCliente, Nro_Documento AS NroDocumento,
                       UsuarioReg, FechaRegistro
                FROM dbo.tbl_cliente
                WHERE Nro_Documento = @NroDocumento AND TipoDocumento=@TipoDocumento";

            await using var conn = new SqlConnection(_connectionString);

            return await conn.QueryFirstOrDefaultAsync<CustomerResponse>(sql, new
            {

                NroDocumento = nroDocumento,
                TipoDocumento = tipoDoc
            });
        }

        public async Task<int> UpdateAsync(E.Cliente cliente)
        {
            const string sql = @"
                UPDATE dbo.tbl_cliente
                SET TipoDocumento = @TipoDocumento,
                    NomCliente = @NomCliente,
                    Nro_Documento=@Nro_Documento,
                    UsuarioMod = @UsuarioMod,
                    FechaModificacion = @FechaModificacion
                WHERE IdCliente = @IdCliente;";

            await using var conn = new SqlConnection(_connectionString);

            return await conn.ExecuteAsync(sql, new
            {
                cliente.IdCliente,
                cliente.TipoDocumento,
                cliente.Nro_Documento,
                cliente.NomCliente,
                cliente.UsuarioMod,
                cliente.FechaModificacion
            });
        }

    }
}
