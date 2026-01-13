using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoNova_System.Validaciones
{
    internal class ValidarUsuario
    {

        public bool CamposVacios(TextBox txtUsuario, TextBox txtPassword)//si los campos estan vacios o no
        {
            try
            {
                if (
                    string.IsNullOrEmpty(txtUsuario.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    throw new Exception("Por favor, completa todos los campos.");

                }//si todos los campos estan llenos y no se lanza la excepcion devuelve true

                return true;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Se ha producido un error: ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;//no se puede continuar
            }


        }

        //----------------------------------------------------METODO PARA SOLO VALIDAR LETRAS----------------------------------------------------------------->
        public bool ValidarSoloLetras(TextBox txtUsuario) //usuario debe contener solo letras
        {
            //Validar el campo de Nombre Usuario
            if (!EsTextoValido(txtUsuario.Text))
            {
                MessageBox.Show("El nombre de usuario solo debe contener letras", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private bool EsTextoValido(string texto)//si el texto es valido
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