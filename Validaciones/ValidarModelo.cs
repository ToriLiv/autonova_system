using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoNova_System.Validaciones
{
    internal class ValidarModelo
    {
        public bool CamposVacios(TextBox txtNombreModelo)//parametro
        {
            try
            {
                if (
                    string.IsNullOrEmpty(txtNombreModelo.Text))
                {
                    throw new Exception("Por favor, ingresa un nombre de modelo.");

                }//si el campo esta lleno

                return true;


            }
            catch (Exception ex)   //el modelo puede llevar numeros
            {
                MessageBox.Show(ex.Message, "Se ha producido un error: ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;//no se puede continuar
            }


        }
    }

}  //no se usa validacion de letras porque modelo puede llevar letras


//:)