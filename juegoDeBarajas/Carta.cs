using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace juegoDeBarajas
{
    internal class Carta : PictureBox
    {

        public bool state = false;
        public Label lb;
        public Image tapa = Properties.Resources.Cubierta;
        public Image oculto;
        public int valor;
        public Action<object, EventArgs>? enableall;
        
        public Carta(int valor, Image oculto, string name, Action<object, EventArgs>? enableAll = null) : base()
        {

            this.ocultar();
            this.valor = valor;
            this.oculto = oculto;
            this.Name = name;
            this.enableall = enableAll;
            this.SizeMode = PictureBoxSizeMode.AutoSize;
            this.Cursor = Cursors.Hand;
        }
        protected override void OnClick(EventArgs e)
        {
            if (this.state) this.ocultar(); else this.mostrar();
            if (this.Name == "1") this.terminarJuego();
            int contador = Convert.ToInt32(this.lb.Text);
            this.lb.Text = Convert.ToString(contador += this.valor);
            base.OnClick(e);
        }

        public void ocultar()
        {
            this.Image = this.tapa;
            this.state = false;
        }

        public void mostrar()
        {
            this.Image = this.oculto;
            this.state = true;
            this.Enabled = false;
        }

        private void terminarJuego()
        {
            this.lb.Text = "0";
            this.enableall(this, EventArgs.Empty);
            MessageBox.Show("Perdiste");
            
            return;
        }

    }


}
