// *****************************************************************
// Práctica 07
// Jhoel Beltrán
// Fecha de realizacion: 03/06/2026
// Fecha de entrega: 03/06/2026
// Resultados:
//  * Cliente modificado para usar la clase Protocolo en lugar
//    de manejar directamente Pedido y Respuesta.
// *****************************************************************

using System;
using System.Linq;
using System.Windows.Forms;
using System.Net.Sockets;
using Protocolo;

namespace Cliente
{
    public partial class FrmValidador : Form
    {
        // Instancia de Protocolo para manejar la comunicación
        private Protocolo.Protocolo protocolo;

        public FrmValidador()
        {
            InitializeComponent();
        }

        private void FrmValidador_Load(object sender, EventArgs e)
        {
            try
            {
                // Se establece la conexión usando la clase Protocolo
                protocolo = new Protocolo.Protocolo("127.0.0.1", 8080);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("No se pudo establecer conexión: " + ex.Message, "ERROR");
            }

            panPlaca.Enabled = false;
            chkLunes.Enabled = false;
            chkMartes.Enabled = false;
            chkMiercoles.Enabled = false;
            chkJueves.Enabled = false;
            chkViernes.Enabled = false;
            chkDomingo.Enabled = false;
            chkSabado.Enabled = false;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtPassword.Text;

            if (usuario == "" || contraseña == "")
            {
                MessageBox.Show("Se requiere el ingreso de usuario y contraseña", "ADVERTENCIA");
                return;
            }

            // Se construye el pedido de ingreso
            Pedido pedido = new Pedido
            {
                Comando = "INGRESO",
                Parametros = new[] { usuario, contraseña }
            };

            // Se delega la operación a Protocolo
            Respuesta respuesta = protocolo.HazOperacion(pedido);
            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "OK" && respuesta.Mensaje == "ACCESO_CONCEDIDO")
            {
                panPlaca.Enabled = true;
                panLogin.Enabled = false;
                MessageBox.Show("Acceso concedido", "INFORMACIÓN");
                txtModelo.Focus();
            }
            else if (respuesta.Estado == "NOK" && respuesta.Mensaje == "ACCESO_NEGADO")
            {
                panPlaca.Enabled = false;
                panLogin.Enabled = true;
                MessageBox.Show("No se pudo ingresar, revise credenciales", "ERROR");
                txtUsuario.Focus();
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string modelo = txtModelo.Text;
            string marca = txtMarca.Text;
            string placa = txtPlaca.Text;

            // Se construye el pedido de cálculo
            Pedido pedido = new Pedido
            {
                Comando = "CALCULO",
                Parametros = new[] { modelo, marca, placa }
            };

            Respuesta respuesta = protocolo.HazOperacion(pedido);
            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "NOK")
            {
                MessageBox.Show("Error en la solicitud.", "ERROR");
                chkLunes.Checked = false;
                chkMartes.Checked = false;
                chkMiercoles.Checked = false;
                chkJueves.Checked = false;
                chkViernes.Checked = false;
            }
            else
            {
                var partes = respuesta.Mensaje.Split(' ');
                MessageBox.Show("Se recibió: " + respuesta.Mensaje, "INFORMACIÓN");
                byte resultado = Byte.Parse(partes[1]);
                switch (resultado)
                {
                    case 0b00100000:
                        chkLunes.Checked = true; chkMartes.Checked = false;
                        chkMiercoles.Checked = false; chkJueves.Checked = false;
                        chkViernes.Checked = false; break;
                    case 0b00010000:
                        chkMartes.Checked = true; chkLunes.Checked = false;
                        chkMiercoles.Checked = false; chkJueves.Checked = false;
                        chkViernes.Checked = false; break;
                    case 0b00001000:
                        chkMiercoles.Checked = true; chkLunes.Checked = false;
                        chkMartes.Checked = false; chkJueves.Checked = false;
                        chkViernes.Checked = false; break;
                    case 0b00000100:
                        chkJueves.Checked = true; chkLunes.Checked = false;
                        chkMartes.Checked = false; chkMiercoles.Checked = false;
                        chkViernes.Checked = false; break;
                    case 0b00000010:
                        chkViernes.Checked = true; chkLunes.Checked = false;
                        chkMartes.Checked = false; chkMiercoles.Checked = false;
                        chkJueves.Checked = false; break;
                    default:
                        chkLunes.Checked = false; chkMartes.Checked = false;
                        chkMiercoles.Checked = false; chkJueves.Checked = false;
                        chkViernes.Checked = false; break;
                }
            }
        }

        private void btnNumConsultas_Click(object sender, EventArgs e)
        {
            // Pedido para consultar el contador de este cliente
            Pedido pedido = new Pedido
            {
                Comando = "CONTADOR",
                Parametros = new[] { "hola" }
            };

            Respuesta respuesta = protocolo.HazOperacion(pedido);
            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "NOK")
            {
                MessageBox.Show("Error en la solicitud.", "ERROR");
            }
            else
            {
                var partes = respuesta.Mensaje.Split(' ');
                MessageBox.Show("El número de pedidos recibidos en este cliente es " + partes[0], "INFORMACIÓN");
            }
        }

        private void FrmValidador_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Se cierra la conexión al cerrar el formulario
            protocolo?.Cerrar();
        }
    }
}