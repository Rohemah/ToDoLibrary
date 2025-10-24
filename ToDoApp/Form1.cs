
using ToDoLibrary;
namespace ToDoApp

{
    public partial class Form1 : Form
    {
        TaskManager manager = new TaskManager();

        public Form1()
        {
            InitializeComponent();
            cmbFilter.Items.AddRange(new string[] { "All", "Completed", "Pending" });
            cmbFilter.SelectedIndex = 0;
            RefreshGrid();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            TaskItem task = new TaskItem()
            {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                DueDate = dtpDueDate.Value,
                IsCompleted = false
            };
            manager.AddTask(task);
            RefreshGrid();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null) return;
            int id = (int)dgvTasks.CurrentRow.Cells["TaskId"].Value;
            TaskItem updated = new TaskItem()
            {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                DueDate = dtpDueDate.Value,
                IsCompleted = false
            };
            manager.UpdateTask(id, updated);
            RefreshGrid();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null) return;
            int id = (int)dgvTasks.CurrentRow.Cells["TaskId"].Value;
            manager.DeleteTask(id);
            RefreshGrid();
            ClearFields();
        }

        private void btnMarkCompleted_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null) return;
            int id = (int)dgvTasks.CurrentRow.Cells["TaskId"].Value;
            manager.MarkAsCompleted(id);
            RefreshGrid();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void dgvTasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvTasks.CurrentRow != null)
            {
                txtTitle.Text = dgvTasks.CurrentRow.Cells["Title"].Value.ToString();
                txtDescription.Text = dgvTasks.CurrentRow.Cells["Description"].Value.ToString();
                dtpDueDate.Value = (DateTime)dgvTasks.CurrentRow.Cells["DueDate"].Value;
            }
        }
        private void RefreshGrid()
        {
            var allTasks = manager.GetAllTasks();
            if (cmbFilter.Text == "Completed")
                dgvTasks.DataSource = allTasks.Where(t => t.IsCompleted).ToList();
            else if (cmbFilter.Text == "Pending")
                dgvTasks.DataSource = allTasks.Where(t => !t.IsCompleted).ToList();
            else
                dgvTasks.DataSource = allTasks.ToList();
        }
        private void ClearFields()
        {
            txtTitle.Clear();
            txtDescription.Clear();
        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

