using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoNova_System.Validaciones
{
    internal class ValidaVehiculo
    {


        //----------------------------------------------------METODO PARA SOLO VALIDAR LETRAS----------------------------------------------------------------->
        public bool ValidarSoloLetras(TextBox txtColor) //solo este campos deben ser 100% letras
        {
           
            //Validar el campo de Color
            if (!EsTextoValido(txtColor.Text))
            {
                MessageBox.Show("El color solo debe contener letras", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private bool EsTextoValido(string texto)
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


        //------------------------------------VALIDACION CAMPOS VACIOS------------------------->
        public bool CamposVacios(TextBox txtColor, TextBox txtVin, TextBox txtYear, TextBox txtPrecio)//parametros
        {
            try
            {
                if (
                   
                    string.IsNullOrEmpty(txtColor.Text) ||
                    string.IsNullOrEmpty(txtVin.Text) ||
                    string.IsNullOrEmpty(txtYear.Text) ||
                    string.IsNullOrEmpty(txtPrecio.Text))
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

        //******************ELIMINAR VEHICULO SOLO EN STOCK***************
        public bool VaciosEliminar(TextBox txtIdVehiculo) //elimina un cliente
        {


            if (string.IsNullOrEmpty(txtIdVehiculo.Text))
            {
                MessageBox.Show("Selecciona un vehiculo antes de intentar eliminarlo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true; //si no esta vacio
            }

            return false;//no se puede continuar


        }

        //------------------------------VALIDACION AÑO-----------------------*
        public bool ValidacionYear(TextBox txtYear)
        {


            if (int.TryParse(txtYear.Text, out int cantidad))
            {

                if (cantidad < 0)
                {
                    MessageBox.Show("La año debe ser un numero positivo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;

                }
                return true;
            }
            else
            {
                MessageBox.Show("La año debe ser un numero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        //------------------------------VALIDACION PRECIO-----------------------*
        public bool ValidacionPrecio(TextBox txtPrecio)
        {


            if (decimal.TryParse(txtPrecio.Text, out decimal precio))
            {

                if (precio <= 0)
                {
                    MessageBox.Show("El precio debe ser mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;

                }
                return true;
            }
            else
            {
                MessageBox.Show("El precio debe ser un numero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }



        }

        //****************** validar vin ****************
        public bool ValidarVin(string vin)
        {
            return !string.IsNullOrEmpty(vin) && vin.Length == 17;
        }

    }
}

//:)
