using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AutoNova_System.Validaciones
{
    internal class ValidaCliente
    {

        //----------------------------------------------------METODO PARA SOLO VALIDAR LETRAS----------------------------------------------------------------->
        public bool ValidarSoloLetras(TextBox txtNombreCliente, TextBox txtApellidoCliente)
        {
            //Validar el campo de Nombre
            if (!EsTextoValido(txtNombreCliente.Text))
            {
                MessageBox.Show("El nombre solo debe contener letras", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            //Validar el campo de Apellido
            if (!EsTextoValido(txtApellidoCliente.Text))
            {
                MessageBox.Show("El apellido solo debe contener letras", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private bool EsTextoValido(string texto) //evalua si son solo letras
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

        //----------------------------------------------------METODO CAMPOS VACIOS----------------------------------------------------------------->

        public bool CamposVacios(TextBox txtNombreCliente, TextBox txtApellidoCliente, TextBox txtCorreoCliente, TextBox txtTelefonoCliente, TextBox txtDireccionCliente, TextBox txtDui)
        {
            try
            {
                if (
                    string.IsNullOrEmpty(txtNombreCliente.Text) ||
                    string.IsNullOrEmpty(txtApellidoCliente.Text) ||
                    string.IsNullOrEmpty(txtCorreoCliente.Text) ||
                     string.IsNullOrEmpty(txtDui.Text) ||
                    string.IsNullOrEmpty(txtTelefonoCliente.Text) ||
                    string.IsNullOrEmpty(txtDireccionCliente.Text))
                {
                    throw new Exception("Por favor, completa todos los campos para continuar.");

                }//si todos los campos estan llenos y no se lanza la excepcion devuelve true

                return true;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Se ha producido un error: ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;//no se puede continuar
            }


        }

        public bool VaciosEliminar(TextBox txtIdCliente)  //......................eliminar un cliente....................
        {


            if (string.IsNullOrEmpty(txtIdCliente.Text))
            {
                MessageBox.Show("Selecciona un cliente antes de intentar eliminarlo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true; //si no esta vacio
            }

            return false;//no se puede continuar


        }

        //----------------------------------------------------VALIDA DUI----------------------------------------------------------------->
        public bool ValidarDui(TextBox txtDui)
        {
            string dui = txtDui.Text;
            string patron = @"^\d{8}-\d{1}$";
            return Regex.IsMatch(dui, patron);
        }

        //----------------------------------------------------VALIDA TELEFONO----------------------------------------------------------------->
        public bool ValidarTelefono(TextBox txtTelefono)
        {
            string telefono = txtTelefono.Text;
            string patron = @"^(\+?\d{1,2}\s?)?(\(?\d{3}\)?[\s-]?|\d{3}[\s-]?|(\d{4})-?(\d{4})|(\+503\s?\d{4}-\d{4}))$";
            return Regex.IsMatch(telefono, patron);
        }
    }
}
//:)