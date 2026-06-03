// *****************************************************************
// Práctica 07
// Jhoel Beltrán
// Fecha de realizacion: 03/06/2026
// Fecha de entrega: 03/06/2026
// Resultados:
//  * Se implementó la clase Protocolo que encapsula Pedido y
//    Respuesta, centralizando la lógica de comunicación.
// *****************************************************************

using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace Protocolo
{
    /// <summary>
    /// Representa un pedido enviado por el cliente al servidor.
    /// </summary>
    public class Pedido
    {
        public string Comando { get; set; }
        public string[] Parametros { get; set; }

        /// <summary>
        /// Convierte un mensaje de texto en un objeto Pedido.
        /// </summary>
        public static Pedido Procesar(string mensaje)
        {
            var partes = mensaje.Split(' ');
            return new Pedido
            {
                Comando = partes[0].ToUpper(),
                Parametros = partes.Skip(1).ToArray()
            };
        }

        public override string ToString()
        {
            return $"{Comando} {string.Join(" ", Parametros)}";
        }
    }

    /// <summary>
    /// Representa la respuesta enviada por el servidor al cliente.
    /// </summary>
    public class Respuesta
    {
        public string Estado { get; set; }
        public string Mensaje { get; set; }

        public override string ToString()
        {
            return $"{Estado} {Mensaje}";
        }
    }

    /// <summary>
    /// Encapsula la lógica de comunicación entre Cliente y Servidor
    /// haciendo uso de las clases Pedido y Respuesta.
    /// </summary>
    public class Protocolo
    {
        private TcpClient remoto;
        private NetworkStream flujo;

        /// <summary>
        /// Establece la conexión con el servidor.
        /// </summary>
        public Protocolo(string ip, int puerto)
        {
            remoto = new TcpClient(ip, puerto);
            flujo = remoto.GetStream();
        }

        /// <summary>
        /// Envía un Pedido al servidor y retorna la Respuesta recibida.
        /// </summary>
        public Respuesta HazOperacion(Pedido pedido)
        {
            byte[] bufferTx = Encoding.UTF8.GetBytes(
                pedido.Comando + " " + string.Join(" ", pedido.Parametros));

            flujo.Write(bufferTx, 0, bufferTx.Length);

            byte[] bufferRx = new byte[1024];
            int bytesRx = flujo.Read(bufferRx, 0, bufferRx.Length);
            string mensaje = Encoding.UTF8.GetString(bufferRx, 0, bytesRx);

            var partes = mensaje.Split(' ');
            return new Respuesta
            {
                Estado = partes[0],
                Mensaje = string.Join(" ", partes.Skip(1).ToArray())
            };
        }

        /// <summary>
        /// Cierra la conexión con el servidor.
        /// </summary>
        public void Cerrar()
        {
            flujo?.Close();
            remoto?.Close();
        }
    }
}