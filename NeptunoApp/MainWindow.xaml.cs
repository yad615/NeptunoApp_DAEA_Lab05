using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace NeptunoDbApp
{
    public partial class MainWindow : Window
    {
        private string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=Neptuno;User ID=alcantaraTecsup;Password=Tecsup2020;TrustServerCertificate=True";

        public MainWindow()
        {
            InitializeComponent();
            LoadClientes();
        }

        private void InsertCliente()
        {
            try
            {
                using (var con = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand("USP_InsertarClientes", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@IdCliente", SqlDbType.NChar, 5) { Value = txtIdCliente.Text.Trim() });
                    cmd.Parameters.Add(new SqlParameter("@NombreCompañia", SqlDbType.NVarChar, 40) { Value = txtNombreCompañia.Text.Trim() });

                    cmd.Parameters.AddWithValue("@NombreContacto", string.IsNullOrEmpty(txtNombreContacto.Text.Trim()) ? DBNull.Value : txtNombreContacto.Text.Trim());
                    cmd.Parameters.AddWithValue("@CargoContacto", string.IsNullOrEmpty(txtCargoContacto.Text.Trim()) ? DBNull.Value : txtCargoContacto.Text.Trim());
                    cmd.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(txtDireccion.Text.Trim()) ? DBNull.Value : txtDireccion.Text.Trim());
                    cmd.Parameters.AddWithValue("@Ciudad", string.IsNullOrEmpty(txtCiudad.Text.Trim()) ? DBNull.Value : txtCiudad.Text.Trim());
                    cmd.Parameters.AddWithValue("@Region", string.IsNullOrEmpty(txtRegion.Text.Trim()) ? DBNull.Value : txtRegion.Text.Trim());
                    cmd.Parameters.AddWithValue("@CodPostal", string.IsNullOrEmpty(txtCodPostal.Text.Trim()) ? DBNull.Value : txtCodPostal.Text.Trim());
                    cmd.Parameters.AddWithValue("@Pais", string.IsNullOrEmpty(txtPais.Text.Trim()) ? DBNull.Value : txtPais.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(txtTelefono.Text.Trim()) ? DBNull.Value : txtTelefono.Text.Trim());
                    cmd.Parameters.AddWithValue("@Fax", string.IsNullOrEmpty(txtFax.Text.Trim()) ? DBNull.Value : txtFax.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✅ Cliente insertado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                ClearFields();
                LoadClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al insertar cliente: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateCliente()
        {
            if (dgClientes.SelectedItem == null)
            {
                MessageBox.Show("⚠️ Por favor seleccione un cliente para actualizar", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                using (var con = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand("USP_ActualizarClientes", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text.Trim());
                    cmd.Parameters.AddWithValue("@NombreCompañia", txtNombreCompañia.Text.Trim());
                    cmd.Parameters.AddWithValue("@NombreContacto", string.IsNullOrEmpty(txtNombreContacto.Text.Trim()) ? DBNull.Value : txtNombreContacto.Text.Trim());
                    cmd.Parameters.AddWithValue("@CargoContacto", string.IsNullOrEmpty(txtCargoContacto.Text.Trim()) ? DBNull.Value : txtCargoContacto.Text.Trim());
                    cmd.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(txtDireccion.Text.Trim()) ? DBNull.Value : txtDireccion.Text.Trim());
                    cmd.Parameters.AddWithValue("@Ciudad", string.IsNullOrEmpty(txtCiudad.Text.Trim()) ? DBNull.Value : txtCiudad.Text.Trim());
                    cmd.Parameters.AddWithValue("@Region", string.IsNullOrEmpty(txtRegion.Text.Trim()) ? DBNull.Value : txtRegion.Text.Trim());
                    cmd.Parameters.AddWithValue("@CodPostal", string.IsNullOrEmpty(txtCodPostal.Text.Trim()) ? DBNull.Value : txtCodPostal.Text.Trim());
                    cmd.Parameters.AddWithValue("@Pais", string.IsNullOrEmpty(txtPais.Text.Trim()) ? DBNull.Value : txtPais.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(txtTelefono.Text.Trim()) ? DBNull.Value : txtTelefono.Text.Trim());
                    cmd.Parameters.AddWithValue("@Fax", string.IsNullOrEmpty(txtFax.Text.Trim()) ? DBNull.Value : txtFax.Text.Trim());

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("✅ Cliente actualizado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        ClearFields();
                        LoadClientes();
                    }
                    else
                    {
                        MessageBox.Show("⚠️ No se pudo actualizar el cliente", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al actualizar cliente: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteCliente()
        {
            if (dgClientes.SelectedItem == null)
            {
                MessageBox.Show("⚠️ Por favor seleccione un cliente para eliminar", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("🗑️ ¿Está seguro de que desea eliminar este cliente?\nEsta acción no se puede deshacer.", "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using (var con = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand("USP_EliminarClientes", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text.Trim());

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("✅ Cliente eliminado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        ClearFields();
                        LoadClientes();
                    }
                    else
                    {
                        MessageBox.Show("⚠️ No se pudo eliminar el cliente", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al eliminar cliente: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadClientes()
        {
            try
            {
                using (var con = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand("USP_ListarClientes", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        var clientes = new List<ClienteModel>();

                        while (reader.Read())
                        {
                            clientes.Add(new ClienteModel
                            {
                                IdCliente = reader["IdCliente"].ToString(),
                                NombreCompañia = reader["NombreCompañia"].ToString(),
                                NombreContacto = reader["NombreContacto"]?.ToString() ?? "",
                                CargoContacto = reader["CargoContacto"]?.ToString() ?? "",
                                Direccion = reader["Direccion"]?.ToString() ?? "",
                                Ciudad = reader["Ciudad"]?.ToString() ?? "",
                                Region = reader["Region"]?.ToString() ?? "",
                                CodPostal = reader["CodPostal"]?.ToString() ?? "",
                                Pais = reader["Pais"]?.ToString() ?? "",
                                Telefono = reader["Telefono"]?.ToString() ?? "",
                                Fax = reader["Fax"]?.ToString() ?? ""
                            });
                        }

                        dgClientes.ItemsSource = clientes;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al cargar clientes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearFields()
        {
            txtIdCliente.Clear();
            txtNombreCompañia.Clear();
            txtNombreContacto.Clear();
            txtCargoContacto.Clear();
            txtDireccion.Clear();
            txtCiudad.Clear();
            txtRegion.Clear();
            txtCodPostal.Clear();
            txtPais.Clear();
            txtTelefono.Clear();
            txtFax.Clear();
            dgClientes.SelectedItem = null;
            txtIdCliente.IsReadOnly = false; 
            txtIdCliente.Focus();
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtIdCliente.Text))
            {
                MessageBox.Show("⚠️ El ID del cliente es requerido", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtIdCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombreCompañia.Text))
            {
                MessageBox.Show("⚠️ El nombre de la compañía es requerido", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNombreCompañia.Focus();
                return false;
            }

            if (txtIdCliente.Text.Trim().Length > 5)
            {
                MessageBox.Show("⚠️ El ID del cliente no puede tener más de 5 caracteres", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtIdCliente.Focus();
                return false;
            }

            return true;
        }

        private void BtnInsert_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateFields()) InsertCliente();
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateFields()) UpdateCliente();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteCliente();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void DgClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgClientes.SelectedItem is ClienteModel cliente)
            {
                txtIdCliente.Text = cliente.IdCliente;
                txtNombreCompañia.Text = cliente.NombreCompañia;
                txtNombreContacto.Text = cliente.NombreContacto;
                txtCargoContacto.Text = cliente.CargoContacto;
                txtDireccion.Text = cliente.Direccion;
                txtCiudad.Text = cliente.Ciudad;
                txtRegion.Text = cliente.Region;
                txtCodPostal.Text = cliente.CodPostal;
                txtPais.Text = cliente.Pais;
                txtTelefono.Text = cliente.Telefono;
                txtFax.Text = cliente.Fax;
                txtIdCliente.IsReadOnly = true;

            }
        }
    }

    public class ClienteModel
    {
        public string IdCliente { get; set; }
        public string NombreCompañia { get; set; }
        public string NombreContacto { get; set; }
        public string CargoContacto { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Region { get; set; }
        public string CodPostal { get; set; }
        public string Pais { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
    }
}