namespace QuanLyMayTinh
{
    public partial class frmMain : Form
    {
        private DanhSachMT DSMT;

        public frmMain()
        {
            InitializeComponent();
            DSMT = new DanhSachMT();

        }

        private void quảnLýSinhViệnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frmStudent();
            frm.ShowDialog();
        }

        private void quảnLýMáyTínhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frmComputercs();
            frm.ShowDialog();
        }

        private void mnuQuanLyMuonTra_Click(object sender, EventArgs e)
        {
            var frm = new frmMuon_Tra();
            frm.ShowDialog();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }


    }
}