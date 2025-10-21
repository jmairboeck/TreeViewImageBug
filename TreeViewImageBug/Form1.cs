using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TreeViewImageBug {
  public partial class Form1 : Form {
    public Form1() {
      InitializeComponent();
      treeView1.Nodes[0].Expand();
    }

    private void button1_Click(object sender, EventArgs e) {
      if (!imageList1.Images.ContainsKey("help")) {
        imageList1.Images.Add("help", Properties.Resources.help);
      }
    }

    private void button2_Click(object sender, EventArgs e) {
      imageList1.Images.RemoveByKey("ok");
    }
  }
}
