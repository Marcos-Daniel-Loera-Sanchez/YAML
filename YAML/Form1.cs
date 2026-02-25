using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace YAML
{
    public partial class Form1 : Form
    {
        public class Estudiante
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Carrera { get; set; }
        }
        private List<Estudiante> lista = new List<Estudiante>();
        private BindingSource bindingSource = new BindingSource();
        private string rutaArchivoActual = "";
        public Form1()
        {
            InitializeComponent();
            dataGridView1.AllowUserToAddRows = false;
        }
        private void CargarEnGrid()
        {
            bindingSource.DataSource = null;
            bindingSource.DataSource = lista;
            dataGridView1.DataSource = bindingSource;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivos YAML (*.yaml)|*.yaml";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = sfd.FileName;

                lista = new List<Estudiante>
        {
            new Estudiante { Id = 1, Nombre = "Marcos", Carrera = "Sistemas" }
        };

                GuardarYAML(rutaArchivoActual);
                CargarEnGrid();

                MessageBox.Show("Archivo YAML creado correctamente.");
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos YAML (*.yaml)|*.yaml";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = ofd.FileName;

                var deserializer = new DeserializerBuilder()
                    .IgnoreUnmatchedProperties()
                    .WithNamingConvention(PascalCaseNamingConvention.Instance)
                    .Build();

                string yaml = File.ReadAllText(rutaArchivoActual);

                lista = deserializer.Deserialize<List<Estudiante>>(yaml);

                CargarEnGrid();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            lista.Add(new Estudiante());
            CargarEnGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                lista.RemoveAt(dataGridView1.CurrentRow.Index);
                CargarEnGrid();
            }
        }
        

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(rutaArchivoActual))
            {
                MessageBox.Show("No hay archivo cargado.");
                return;
            }

            GuardarYAML(rutaArchivoActual);
            MessageBox.Show("Cambios guardados correctamente.");
        }
        private void GuardarYAML(string ruta)
        {
            var serializer = new SerializerBuilder()
        .WithNamingConvention(PascalCaseNamingConvention.Instance)
        .Build();

            string yaml = serializer.Serialize(lista);

            File.WriteAllText(ruta, yaml);
        }
    }
}
