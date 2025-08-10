using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Cliente
    {
        public int IdCliente { get; private set; } = default!;
        public string? TipoDocumento { get; private set; } = default!;
        public string? NomCliente { get; private set; } = default!;
        public string? Nro_Documento { get; private set; } = default!;
        public string UsuarioReg { get; private set; } = default!;
        public DateTime FechaRegistro { get; private set; } = default!;
        public string UsuarioMod { get; private set; } = default!;
        public DateTime FechaModificacion { get; private set; } = default!;

        public static  Cliente Create(string? tipoDocumento, string? nomCliente,
                                    string? nro_Documento, string usuarioReg)
        {
            return new Cliente
            {
                TipoDocumento = tipoDocumento,
                NomCliente = nomCliente,
                Nro_Documento = nro_Documento,
                UsuarioReg = usuarioReg
            };
        }

        public static Cliente Update(int id, string tipoDocumento, string nomCliente,string nro_Documento, string usuarioMod)
        {
            return new Cliente
            {
                IdCliente = id,
                TipoDocumento = tipoDocumento,
                NomCliente = nomCliente,
                Nro_Documento= nro_Documento,
                UsuarioMod = usuarioMod,
                FechaModificacion = DateTime.UtcNow
            };
        }


    }
}
