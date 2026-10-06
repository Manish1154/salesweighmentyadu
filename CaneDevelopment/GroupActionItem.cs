using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CaneDevelopment
{
    public partial class GroupActionItem : Control
    {
        public GroupActionItem()
        {
            InitializeComponent();


        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }
        private string _menu, _form, _action;
        public string Menu
        {
            get
            {
                return _menu;
            }
            set
            {
                _menu = value;
                lblMenu.Text = _menu;

            }
        }
        public string Form
        {
            get
            {
                return _form;
            }
            set
            {
                _form = value;
                lblForm.Text = value;
            }
        }
        public string Action
        {
            get
            {
                return _action;
            }
            set
            {
                _action = value;
                lblAction.Text = value;
            }
        }

    }
}
