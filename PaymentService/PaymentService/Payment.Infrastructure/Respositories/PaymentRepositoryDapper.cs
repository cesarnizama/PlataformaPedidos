using Dapper;
using Npgsql;
using Payment.Application.Dtos;
using Payment.Application.Interfaces;
using Payment.Domain.Enums;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using E = Payment.Domain.Entities;

namespace Payment.Infrastructure.Respositories
{
    public class PaymentRepositoryDapper : IPaymentRepository
    {
        private readonly string _connectionString;

        public PaymentRepositoryDapper(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public async Task<int> RegistrarPago(Domain.Entities.Pago payment)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"INSERT INTO public.Tbl_Pago(
	                    IdPedido,NroDocumento,TipoDocumento,TotalPago,TipoMoneda,EstadoPagoExt,UsuRegistro,FechaRegistro,ProveedorPago)
	                    VALUES (@IdPedido, @NroDocumento,@TipoDocumento,@TotalPago,@TipoMoneda,@EstadoPagoExt,@UsuRegistro,@FechaRegistro,@ProveedorPago)
                    RETURNING IdPago";
            return await conn.ExecuteScalarAsync<int>(sql, new
            {
                payment.IdPedido,
                payment.NroDocumento,
                payment.TipoDocumento,
                payment.TotalPago,
                payment.TipoMoneda,
                payment.EstadoPagoExt,
                payment.UsuRegistro,
                payment.FechaRegistro,
                payment.ProveedorPago
            });
        }


        public async Task<int> CreateAsync(Domain.Entities.Payment payment)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"INSERT INTO public.payment(
	                    method, currency, amount, event_id, status, user_id, created_date, created_by, modified_date, modified_by)
	                    VALUES (@Provider, @Currency, @Amount, @EventId, @Status, @UserId, @CreatedDate, @CreatedBy, @ModifiedDate, @ModifiedBy)
                    RETURNING payment_id";
            return await conn.ExecuteScalarAsync<int>(sql, new
            {
                payment.Amount,
                payment.Currency,
                payment.Provider,
                payment.EventId,
                Status = payment.Status.ToString(),
                payment.UserId,
                payment.CreatedDate,
                payment.CreatedBy,
                payment.ModifiedBy,
                payment.ModifiedDate
            });
        }

        public async Task<PaymentResponse> GetByEventIdAsync(Guid eventId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = "SELECT payment_id AS PaymentId, amount AS Amount, user_id AS UserId, event_id AS EventId, created_date AS CreatedDate " +
                "FROM payment WHERE event_id = @eventId";
            return await conn.QueryFirstOrDefaultAsync<PaymentResponse>(sql, new { eventId });
        }

        public async Task ActualizarPagoAsync(int idPago, string Estado, string externalPaymentId, string descripPago, string userIdModified, DateTime modifiedDate)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
            UPDATE Tbl_Pago
            SET EstadoPagoExt = @EstadoPagoExt, IdPagoExterno = COALESCE(@IdPagoExterno, IdPagoExterno), 
            DescripPagoExt = COALESCE(@DescripPagoExt, DescripPagoExt), UsuModificacion = @UsuModificacion, FechaModificacion = @FechaModificacion
            WHERE IdPago = @IdPago";

            await conn.ExecuteAsync(sql, new
            {
                IdPago = idPago,
                EstadoPagoExt = Estado,
                IdPagoExterno = externalPaymentId,
                DescripPagoExt = descripPago,
                UsuModificacion = userIdModified,
                FechaModificacion = modifiedDate
            });
        }

         
        public async Task UpdateStatusAsync(int paymentId, PaymentStatus status, string externalPaymentId, string extra, string userIdModified, DateTime modifiedDate)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
            UPDATE payment
            SET status = @Status, external_payment_id = COALESCE(@ExternalId, external_payment_id), 
            extra = COALESCE(@Extra, extra), modified_by = @UserIdModified, modified_date = @ModifiedDate
            WHERE payment_id = @PaymentId";

            await conn.ExecuteAsync(sql, new
            {
                PaymentId = paymentId,
                Status = status.ToString(),
                ExternalId = externalPaymentId,
                Extra = extra,
                UserIdModified = userIdModified,
                ModifiedDate = modifiedDate
            });
        }
    }
}
