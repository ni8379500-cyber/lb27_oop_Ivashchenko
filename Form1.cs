using System.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lb27_oop_Ivashchenko
{
    public partial class Form1 : Form
    {
        private string currentPath = "";
        public Form1()
        {
            InitializeComponent();
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            string selectedName = listView1.SelectedItems[0].Text;
            string fullPath = Path.Combine(currentPath, selectedName);

            if (File.Exists(fullPath))
            {
                FileInfo file = new FileInfo(fullPath);

                txtFileName.Text = file.Name;
                txtFileType.Text = file.Extension;
                txtFileSize.Text = file.Length.ToString() + " байт";
                txtFullPath.Text = file.FullName;
                txtCreatedDate.Text = file.CreationTime.ToString();
                txtModifiedDate.Text = file.LastWriteTime.ToString();
                txtAttributes.Text = file.Attributes.ToString();

                txtAttributes.Text = file.Attributes.ToString();


                string ext = file.Extension.ToLower();

                if (ext == ".jpg" ||
                    ext == ".jpeg" ||
                    ext == ".png" ||
                    ext == ".bmp" ||
                    ext == ".gif")
                {
                    pictureBox1.Image = Image.FromFile(fullPath);
                }
                else
                {
                    pictureBox1.Image = null;
                }
                if (ext == ".txt")
                {
                    richTextBox1.Text = File.ReadAllText(fullPath);
                }
                else
                {
                    richTextBox1.Clear();
                }
            }
            else if (Directory.Exists(fullPath))
            {
                DirectoryInfo dir = new DirectoryInfo(fullPath);

                txtFileName.Text = dir.Name;
                txtFileType.Text = "Каталог";
                txtFileSize.Text = "-";
                txtFullPath.Text = dir.FullName;
                txtCreatedDate.Text = dir.CreationTime.ToString();
                txtModifiedDate.Text = dir.LastWriteTime.ToString();
                txtAttributes.Text = dir.Attributes.ToString();

                txtAttributes.Text = dir.Attributes.ToString();

                pictureBox1.Image = null;
                richTextBox1.Clear();
                txtAttributes.Clear();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                TreeNode node = new TreeNode(drive.Name);

                node.Tag = drive.Name;

                treeView1.Nodes.Add(node);
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            listView1.Items.Clear();

            string path = e.Node.Tag.ToString();
            currentPath = path;
            try
            {
                DriveInfo drive = new DriveInfo(path);

                txtFileName.Text = drive.Name;
                txtFileType.Text = "Локальний диск";

                if (drive.IsReady)
                {
                    txtFileSize.Text =
                        (drive.TotalSize / 1024 / 1024 / 1024).ToString() + " ГБ";

                    txtFullPath.Text = drive.RootDirectory.FullName;

                    txtCreatedDate.Text = "-";

                    txtModifiedDate.Text =
                        (drive.AvailableFreeSpace / 1024 / 1024 / 1024).ToString() + " ГБ вільно";
                }

                pictureBox1.Image = null;
                richTextBox1.Clear();
            }
            catch
            {
            }
            try
            {
                DirectoryInfo dir = new DirectoryInfo(path);

                foreach (DirectoryInfo folder in dir.GetDirectories())
                {
                    ListViewItem item = new ListViewItem(folder.Name);

                    item.SubItems.Add("Папка");
                    item.SubItems.Add("");

                    item.Tag = folder.FullName;

                    listView1.Items.Add(item);
                }

                foreach (FileInfo file in dir.GetFiles())
                {
                    ListViewItem item = new ListViewItem(file.Name);

                    item.SubItems.Add(file.Extension);
                    item.SubItems.Add(file.Length.ToString());

                    item.Tag = file.FullName;

                    listView1.Items.Add(item);
                }
            }
        
            catch
            {
                MessageBox.Show("Немає доступу до каталогу");
            }
        }
        

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            string selectedName = listView1.SelectedItems[0].Text;
            string newPath = Path.Combine(currentPath, selectedName);

            if (Directory.Exists(newPath))
            {
                currentPath = newPath;

                listView1.Items.Clear();

                try
                {
                    DirectoryInfo dir = new DirectoryInfo(currentPath);

                    foreach (DirectoryInfo folder in dir.GetDirectories())
                    {
                        ListViewItem item = new ListViewItem(folder.Name);

                        item.SubItems.Add("Папка");
                        item.SubItems.Add("");

                        listView1.Items.Add(item);
                    }

                    foreach (FileInfo file in dir.GetFiles())
                    {
                        ListViewItem item = new ListViewItem(file.Name);

                        item.SubItems.Add(file.Extension);
                        item.SubItems.Add(file.Length.ToString());

                        listView1.Items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                DirectoryInfo parent = Directory.GetParent(currentPath);

                if (parent == null)
                    return;

                currentPath = parent.FullName;

                DirectoryInfo dirInfo = new DirectoryInfo(currentPath);

                txtFileName.Text = dirInfo.Name;
                txtFileType.Text = "Каталог";
                txtFileSize.Text = "-";
                txtFullPath.Text = dirInfo.FullName;
                txtCreatedDate.Text = dirInfo.CreationTime.ToString();
                txtModifiedDate.Text = dirInfo.LastWriteTime.ToString();

                pictureBox1.Image = null;
                richTextBox1.Clear();

                listView1.Items.Clear();

                DirectoryInfo dir = new DirectoryInfo(currentPath);

                foreach (DirectoryInfo folder in dir.GetDirectories())
                {
                    ListViewItem item = new ListViewItem(folder.Name);

                    item.SubItems.Add("Папка");
                    item.SubItems.Add("");

                    listView1.Items.Add(item);
                }

                foreach (FileInfo file in dir.GetFiles())
                {
                    ListViewItem item = new ListViewItem(file.Name);

                    item.SubItems.Add(file.Extension);
                    item.SubItems.Add(file.Length.ToString());

                    listView1.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void groupBoxInfo_Enter(object sender, EventArgs e)
        {

        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();

            string fileFilter = txtFileFilter.Text.ToLower();
            string folderFilter = txtFolderFilter.Text.ToLower();

            try
            {
                DirectoryInfo dir = new DirectoryInfo(currentPath);

                foreach (DirectoryInfo folder in dir.GetDirectories())
                {
                    if (folder.Name.ToLower().Contains(folderFilter))
                    {
                        ListViewItem item = new ListViewItem(folder.Name);

                        item.SubItems.Add("Папка");
                        item.SubItems.Add("");

                        item.Tag = folder.FullName;

                        listView1.Items.Add(item);
                    }
                }

                foreach (FileInfo file in dir.GetFiles())
                {
                    if (file.Name.ToLower().Contains(fileFilter))
                    {
                        ListViewItem item = new ListViewItem(file.Name);

                        item.SubItems.Add(file.Extension);
                        item.SubItems.Add(file.Length.ToString());

                        item.Tag = file.FullName;

                        listView1.Items.Add(item);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Помилка фільтрації");
            }
        }
    }
}
