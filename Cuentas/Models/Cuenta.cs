using System.Security.Cryptography.X509Certificates;

namespace Cuentas.Models
{
    public class Cuenta
    {
        public int Id { get; set; }
        public string numero { get; set; }
        public string descripcion { get; set; }
        public double creditos { get; set; }
        public double debitos { get; set; }
        public double balance { get; set; }



        public Cuenta()
        {
            this.creditos =0;
            this.debitos = 0;
            this.balance = 0;
        }

        public Cuenta( int id, string numero, string descripcion, double creditos, double debitos, double balance)
        {
            this.numero = numero;
            this.descripcion = descripcion;
            this.creditos = creditos;
            this.debitos = debitos;
            this.balance = balance;
            this.balance = creditos - debitos;

        }
        public void setbalance()
        {
            this.balance = this.creditos - this.debitos;
        }
        public void setCredito (double creditos)
        {
            this.creditos += creditos;
        }
        public void setDebitos(double monton)
        {
            this.debitos = monton;
        }
    }
}