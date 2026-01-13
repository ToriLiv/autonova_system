using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoNova_System.Validaciones
{
    class ValidarProveedor
    {
        public bool CamposVacios(TextBox txtNombreProveedor)//parametro
        {
            try
            {
                if (
                    string.IsNullOrEmpty(txtNombreProveedor.Text))
                {
                    throw new Exception("Por favor, ingresa un nombre de proveedor.");

                }//si el campo proveedor esta vacio o no
                return true;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Se ha producido un error: ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;//no se puede continuar
            }


        }


        //----------------------------------------------------METODO PARA SOLO VALIDAR LETRAS----------------------------------------------------------------->
        public bool ValidarSoloLetras(TextBox txtNombreProveedor) //proveedor debe contener solo letras
        {
            //Validar el campo de Nombre Proveedor
            if (!EsTextoValido(txtNombreProveedor.Text))
            {
                MessageBox.Show("El nombre solo debe contener letras", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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