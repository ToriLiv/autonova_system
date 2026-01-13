using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//:)
namespace AutoNova_System.Validaciones
{
    internal class ValidarMarca
    {

        public bool CamposVacios(TextBox txtNombreMarca)//parametro
        {
            try
            {
                if (
                    string.IsNullOrEmpty(txtNombreMarca.Text))
                {
                    throw new Exception("Por favor, ingresa un nombre de marca.");

                }//si el campo esta lleno

                return true;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Se ha producido un error: ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;//no se puede continuar
            }


        }


        //----------------------------------------------------METODO PARA SOLO VALIDAR LETRAS----------------------------------------------------------------->
        public bool ValidarSoloLetras(TextBox txtNombreMarca)
        {
            //Validar el campo de Nombre Proveedor
            if (!EsTextoValido(txtNombreMarca.Text))
            {
                MessageBox.Show("El nombre solo debe contener letras", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private bool EsTextoValido(string texto)   //Si el texto es valido
        {
            foreach (char c in texto)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    return false;
                }
            }
            return true;
        }



    }
}


//:)
