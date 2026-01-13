using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

//:)
namespace AutoNova_System.Validaciones
{
    internal class ValidaFactura
    {
        //----------------------------------------------------METODO PARA SOLO VALIDAR LETRAS------------------------------------------------------------->
        public bool ValidarSoloLetras(TextBox txtNombre, TextBox txtApellido)
        {
            //Validar el campo de Nombre
            if (!EsTextoValido(txtNombre.Text))
            {
                MessageBox.Show("El nombre solo debe contener letras", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            //Validar el campo de Apellido
            if (!EsTextoValido(txtApellido.Text))
            {
                MessageBox.Show("El apellido solo debe contener letras", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


         
            return true;
        }

        private bool EsTextoValido(string texto)//evalua si son solo letras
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


        //---------------------------------------------------VALIDA CAMPOS VACIOS----------------------------------------->
        public bool CamposVacios(TextBox txtNombre, TextBox txtApellido, TextBox txtTelefono, TextBox txtCorreo, TextBox txtDireccion, TextBox txtDui)
        {
            try
            {
                if (
                    string.IsNullOrEmpty(txtNombre.Text) ||
                    string.IsNullOrEmpty(txtApellido.Text) ||
                    string.IsNullOrEmpty(txtTelefono.Text) ||
                     string.IsNullOrEmpty(txtCorreo.Text) ||
                      string.IsNullOrEmpty(txtDireccion.Text) ||
                    string.IsNullOrEmpty(txtDui.Text))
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

        //----------------------------------------------------VALIDAR DUI----------------------------------------------------------------->
        public bool ValidarDui(TextBox txtDui)
        { 
            string dui = txtDui.Text; 
            string patron = @"^\d{8}-\d{1}$";
            return Regex.IsMatch(dui, patron);
        }

        //----------------------------------------------------VALIDAR TELEFONO----------------------------------------------------------------->
        public bool ValidarTelefono(TextBox txtTelefono)
        {
            string telefono = txtTelefono.Text;
            string patron = @"^(\+?\d{1,2}\s?)?(\(?\d{3}\)?[\s-]?|\d{3}[\s-]?|(\d{4})-?(\d{4})|(\+503\s?\d{4}-\d{4}))$";
            return Regex.IsMatch(telefono, patron);
        }

        //----------------------------------------------------VALIDAR CORREO----------------------------------------------------------------->
        public bool ValidarCorreo(TextBox txtCorreo)
        {
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (!Regex.IsMatch(txtCorreo.Text, patron))
            {
                MessageBox.Show("Correo inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }


    }
}

//:)