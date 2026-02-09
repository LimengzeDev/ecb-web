using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x02000040 RID: 64
	internal class TreeNodeCollectionEditor : CollectionEditor
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x00012528 File Offset: 0x00011528
		public TreeNodeCollectionEditor() : base(typeof(TreeNodeCollection))
		{
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00012548 File Offset: 0x00011548
		protected override CollectionEditor.CollectionForm CreateCollectionForm()
		{
			return new TreeNodeCollectionEditor.TreeNodeCollectionForm(this);
		}

		// Token: 0x02000041 RID: 65
		private class TreeNodeCollectionForm : CollectionEditor.CollectionForm
		{
			// Token: 0x060003E9 RID: 1001 RVA: 0x0001255C File Offset: 0x0001155C
			public TreeNodeCollectionForm(CollectionEditor editor) : base(editor)
			{
				this.InitializeComponent();
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x060003EA RID: 1002 RVA: 0x00012644 File Offset: 0x00011644
			private TreeView TreeView
			{
				get
				{
					if (base.Context != null && base.Context.Instance is TreeView)
					{
						return (TreeView)base.Context.Instance;
					}
					return null;
				}
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x060003EB RID: 1003 RVA: 0x00012680 File Offset: 0x00011680
			// (set) Token: 0x060003EC RID: 1004 RVA: 0x00012698 File Offset: 0x00011698
			private TreeNode SelectedNode
			{
				get
				{
					return this.tvNodes.SelectedNode;
				}
				set
				{
					this.tvNodes.SelectedNode = value;
					if (value == null)
					{
						this.propGrid.SelectedObject = null;
						this.lblProp.Text = "Properties:";
						this.btnAddChild.Enabled = false;
						this.btnDelete.Enabled = false;
						this.upButton.Enabled = false;
						this.downButton.Enabled = false;
						this.leftButton.Enabled = false;
						this.rightButton.Enabled = false;
						return;
					}
					this.propGrid.SelectedObject = value.Tag;
					this.lblProp.Text = value.Text + "'s Properties:";
					this.btnAddChild.Enabled = true;
					this.btnDelete.Enabled = true;
					this.upButton.Enabled = (value.PrevNode != null);
					this.downButton.Enabled = (value.NextNode != null);
					this.leftButton.Enabled = (value.Parent != null);
					this.rightButton.Enabled = (value.PrevNode != null);
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x060003ED RID: 1005 RVA: 0x000127BC File Offset: 0x000117BC
			// (set) Token: 0x060003EE RID: 1006 RVA: 0x00012840 File Offset: 0x00011840
			private int NextNode
			{
				get
				{
					if (this.TreeView != null && this.TreeView.Site != null)
					{
						IDictionaryService dictionaryService = (IDictionaryService)this.TreeView.Site.GetService(typeof(IDictionaryService));
						if (dictionaryService != null)
						{
							object value = dictionaryService.GetValue(this.NextNodeKey);
							if (value != null)
							{
								this.nextNode = (int)value;
							}
							else
							{
								this.nextNode = 0;
								dictionaryService.SetValue(this.NextNodeKey, 0);
							}
						}
					}
					return this.nextNode;
				}
				set
				{
					this.nextNode = value;
					if (this.TreeView != null && this.TreeView.Site != null)
					{
						IDictionaryService dictionaryService = (IDictionaryService)this.TreeView.Site.GetService(typeof(IDictionaryService));
						if (dictionaryService != null)
						{
							dictionaryService.SetValue(this.NextNodeKey, this.nextNode);
						}
					}
				}
			}

			// Token: 0x060003EF RID: 1007 RVA: 0x000128A4 File Offset: 0x000118A4
			private TreeNode Add(TreeNode parent)
			{
				string text = "Node" + this.NextNode++.ToString();
				TreeNode treeNode;
				TreeNodeCollection nodes;
				if (parent == null)
				{
					treeNode = this.tvNodes.Nodes.Add(text);
					nodes = this.tvWebNodes.Nodes;
				}
				else
				{
					treeNode = parent.Nodes.Add(text);
					parent.Expand();
					nodes = ((TreeNode)parent.Tag).Nodes;
				}
				TreeNode treeNode2 = new TreeNode();
				treeNode2.Text = text;
				nodes.Add(treeNode2);
				treeNode.Tag = treeNode2;
				this.btnApply.Enabled = true;
				return treeNode;
			}

			// Token: 0x060003F0 RID: 1008 RVA: 0x00012948 File Offset: 0x00011948
			private void BtnAddChild_click(object sender, EventArgs e)
			{
				this.Add(this.SelectedNode);
				this.SelectedNode = this.SelectedNode;
			}

			// Token: 0x060003F1 RID: 1009 RVA: 0x00012970 File Offset: 0x00011970
			private void BtnAddRoot_click(object sender, EventArgs e)
			{
				TreeNode selectedNode = this.Add(null);
				if (this.SelectedNode == null)
				{
					this.SelectedNode = selectedNode;
					return;
				}
				this.SelectedNode = this.SelectedNode;
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x000129A4 File Offset: 0x000119A4
			private void BtnDelete_click(object sender, EventArgs e)
			{
				if (this.SelectedNode == null)
				{
					return;
				}
				TreeNode selectedNode = null;
				if (this.SelectedNode.NextNode != null)
				{
					selectedNode = this.SelectedNode.NextNode;
				}
				else if (this.SelectedNode.PrevNode != null)
				{
					selectedNode = this.SelectedNode.PrevNode;
				}
				else if (this.SelectedNode.Parent != null)
				{
					selectedNode = this.SelectedNode.Parent;
				}
				((TreeNode)this.SelectedNode.Tag).Remove();
				this.SelectedNode.Remove();
				this.btnApply.Enabled = true;
				this.SelectedNode = selectedNode;
			}

			// Token: 0x060003F3 RID: 1011 RVA: 0x00012A40 File Offset: 0x00011A40
			private void BtnOK_click(object sender, EventArgs e)
			{
				object[] array = new object[checked((uint)this.tvWebNodes.Nodes.Count)];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = ((ICloneable)this.tvWebNodes.Nodes[i]).Clone();
				}
				base.Items = array;
				this.btnApply.Enabled = false;
			}

			// Token: 0x060003F4 RID: 1012 RVA: 0x00012AA0 File Offset: 0x00011AA0
			private void InitializeComponent()
			{
				this.tvNodes.Location = new Point(10, 30);
				this.tvNodes.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
				this.tvNodes.Size = new Size(271, 260);
				this.tvNodes.TabIndex = 1;
				this.tvNodes.Text = "tvNodes";
				this.tvNodes.HideSelection = false;
				this.tvNodes.ImageIndex = 0;
				this.tvNodes.Indent = 19;
				this.tvNodes.LabelEdit = true;
				this.tvNodes.AfterLabelEdit += this.TvNodes_afterLabelEdit;
				this.tvNodes.AfterSelect += this.TvNodes_afterSelect;
				this.propGrid.CommandsVisibleIfAvailable = true;
				this.propGrid.Location = new Point(316, 30);
				this.propGrid.Size = new Size(215, 260);
				this.propGrid.TabIndex = 10;
				this.propGrid.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right);
				this.propGrid.PropertyValueChanged += this.PropertyChanged;
				this.btnOK.Location = new Point(256, 352);
				this.btnOK.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
				this.btnOK.Size = new Size(75, 23);
				this.btnOK.TabIndex = 11;
				this.btnOK.Text = "OK";
				this.btnOK.DialogResult = DialogResult.OK;
				this.btnOK.Click += this.BtnOK_click;
				this.btnCancel.Location = new Point(350, 352);
				this.btnCancel.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
				this.btnCancel.Size = new Size(75, 23);
				this.btnCancel.TabIndex = 12;
				this.btnCancel.Text = "Cancel";
				this.btnCancel.DialogResult = DialogResult.Cancel;
				this.btnApply.Enabled = false;
				this.btnApply.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
				this.btnApply.Location = new Point(444, 352);
				this.btnApply.Size = new Size(80, 23);
				this.btnApply.TabIndex = 13;
				this.btnApply.Text = "Apply";
				this.btnApply.Click += this.BtnOK_click;
				this.upButton.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
				this.upButton.Location = new Point(286, 30);
				this.upButton.Size = new Size(23, 23);
				this.upButton.TabIndex = 2;
				this.upButton.Image = new Icon(typeof(CollectionEditor), "SortUp.ico").ToBitmap();
				this.upButton.Click += this.UpButton_click;
				this.downButton.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
				this.downButton.Location = new Point(286, 59);
				this.downButton.Size = new Size(23, 23);
				this.downButton.TabIndex = 3;
				this.downButton.Image = new Icon(typeof(CollectionEditor), "SortDown.ico").ToBitmap();
				this.downButton.Click += this.DownButton_click;
				this.leftButton.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
				this.leftButton.Location = new Point(286, 88);
				this.leftButton.Size = new Size(23, 23);
				this.leftButton.TabIndex = 4;
				this.leftButton.Image = new Icon(typeof(CollectionEditor), "SortDown.ico").ToBitmap();
				this.leftButton.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
				this.leftButton.Click += this.LeftButton_click;
				this.rightButton.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
				this.rightButton.Location = new Point(286, 117);
				this.rightButton.Size = new Size(23, 23);
				this.rightButton.TabIndex = 5;
				this.rightButton.Image = new Icon(typeof(CollectionEditor), "SortDown.ico").ToBitmap();
				this.rightButton.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);
				this.rightButton.Click += this.RightButton_click;
				this.Text = "TreeNodeEditor";
				base.AcceptButton = this.btnOK;
				this.AutoScaleBaseSize = new Size(5, 13);
				base.CancelButton = this.btnCancel;
				base.ClientSize = new Size(539, 380);
				base.MinimumSize = new Size(544, 383);
				base.MaximizeBox = false;
				base.MinimizeBox = false;
				base.ShowInTaskbar = false;
				base.StartPosition = FormStartPosition.CenterScreen;
				this.btnAddRoot.Location = new Point(14, 302);
				this.btnAddRoot.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
				this.btnAddRoot.Size = new Size(80, 23);
				this.btnAddRoot.TabIndex = 6;
				this.btnAddRoot.Text = "Add Root";
				this.btnAddRoot.ImageAlign = ContentAlignment.MiddleLeft;
				this.btnAddRoot.Click += this.BtnAddRoot_click;
				this.btnAddChild.Enabled = false;
				this.btnAddChild.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
				this.btnAddChild.Location = new Point(107, 302);
				this.btnAddChild.Size = new Size(80, 23);
				this.btnAddChild.TabIndex = 7;
				this.btnAddChild.Text = "Add Child";
				this.btnAddChild.ImageAlign = ContentAlignment.MiddleLeft;
				this.btnAddChild.Click += this.BtnAddChild_click;
				this.btnDelete.Enabled = false;
				this.btnDelete.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
				this.btnDelete.Location = new Point(200, 302);
				this.btnDelete.Size = new Size(80, 23);
				this.btnDelete.TabIndex = 8;
				this.btnDelete.Text = "Delete";
				this.btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
				this.btnDelete.Click += this.BtnDelete_click;
				this.groupBox1.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
				this.groupBox1.Location = new Point(8, 340);
				this.groupBox1.Size = new Size(524, 8);
				this.groupBox1.TabIndex = 9;
				this.groupBox1.TabStop = false;
				this.groupBox1.Text = "";
				this.lblNodes.Location = new Point(10, 10);
				this.lblNodes.Size = new Size(150, 13);
				this.lblNodes.TabIndex = 0;
				this.lblNodes.TabStop = false;
				this.lblNodes.Text = "Select Node To Edit:";
				this.lblProp.Location = new Point(314, 10);
				this.lblProp.Size = new Size(220, 13);
				this.lblProp.TabIndex = 0;
				this.lblProp.TabStop = false;
				this.lblProp.Text = "Properties:";
				this.lblProp.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right);
				base.Controls.Clear();
				base.Controls.AddRange(new Control[]
				{
					this.btnDelete,
					this.propGrid,
					this.lblNodes,
					this.lblProp,
					this.btnAddRoot,
					this.btnCancel,
					this.btnOK,
					this.btnAddChild,
					this.btnApply,
					this.groupBox1,
					this.upButton,
					this.downButton,
					this.leftButton,
					this.rightButton,
					this.tvNodes
				});
			}

			// Token: 0x060003F5 RID: 1013 RVA: 0x00013304 File Offset: 0x00012304
			protected override void OnEditValueChanged()
			{
				if (base.EditValue != null)
				{
					TreeNodeCollection treeNodeCollection = (TreeNodeCollection)base.EditValue;
					this.tvWebNodes.Site = ((TreeView)treeNodeCollection.Parent).Site;
					object[] items = base.Items;
					TreeNode[] array = new TreeNode[checked((uint)items.Length)];
					this.tvWebNodes.Nodes.Clear();
					for (int i = 0; i < items.Length; i++)
					{
						TreeNode treeNode = (TreeNode)((ICloneable)((TreeNode)items[i])).Clone();
						array[i] = this.WebNodeToFormNode(treeNode);
						this.tvWebNodes.Nodes.Add(treeNode);
					}
					this.tvWebNodes.TreeNodeTypes.Clear();
					foreach (object obj in ((TreeView)treeNodeCollection.Parent).TreeNodeTypes)
					{
						TreeNodeType treeNodeType = (TreeNodeType)obj;
						this.tvWebNodes.TreeNodeTypes.Add((TreeNodeType)treeNodeType.Clone());
					}
					this.tvNodes.Nodes.Clear();
					this.tvNodes.Nodes.AddRange(array);
					if (this.tvNodes.Nodes.Count > 0)
					{
						this.SelectedNode = this.tvNodes.Nodes[0];
					}
					else
					{
						this.SelectedNode = null;
					}
					this.btnApply.Enabled = false;
				}
			}

			// Token: 0x060003F6 RID: 1014 RVA: 0x00013494 File Offset: 0x00012494
			private void TvNodes_afterSelect(object sender, TreeViewEventArgs e)
			{
				this.SelectedNode = e.Node;
			}

			// Token: 0x060003F7 RID: 1015 RVA: 0x000134B0 File Offset: 0x000124B0
			private void TvNodes_afterLabelEdit(object sender, NodeLabelEditEventArgs e)
			{
				((TreeNode)e.Node.Tag).Text = e.Label;
				this.propGrid.Refresh();
				this.btnApply.Enabled = true;
			}

			// Token: 0x060003F8 RID: 1016 RVA: 0x000134F0 File Offset: 0x000124F0
			private TreeNode WebNodeToFormNode(TreeNode webNode)
			{
				TreeNode treeNode = new TreeNode();
				treeNode.Text = webNode.Text;
				treeNode.Tag = webNode;
				treeNode.Expand();
				for (int i = 0; i < webNode.Nodes.Count; i++)
				{
					treeNode.Nodes.Add(this.WebNodeToFormNode(webNode.Nodes[i]));
				}
				return treeNode;
			}

			// Token: 0x060003F9 RID: 1017 RVA: 0x00013554 File Offset: 0x00012554
			private void PropertyChanged(object sender, PropertyValueChangedEventArgs e)
			{
				if (e.ChangedItem.Label == "Text")
				{
					this.SelectedNode.Text = (string)e.ChangedItem.Value;
				}
				this.btnApply.Enabled = true;
			}

			// Token: 0x060003FA RID: 1018 RVA: 0x000135A0 File Offset: 0x000125A0
			private void DownButton_click(object sender, EventArgs e)
			{
				TreeNode selectedNode = this.SelectedNode;
				TreeNode treeNode = selectedNode.NextNode;
				TreeNodeCollection nodes;
				TreeNodeCollection nodes2;
				if (selectedNode.Parent != null)
				{
					nodes = selectedNode.Parent.Nodes;
					nodes2 = ((TreeNode)((TreeNode)selectedNode.Tag).Parent).Nodes;
				}
				else
				{
					nodes = this.tvNodes.Nodes;
					nodes2 = this.tvWebNodes.Nodes;
				}
				((TreeNode)selectedNode.Tag).Remove();
				selectedNode.Remove();
				nodes.Insert(treeNode.Index + 1, selectedNode);
				nodes2.AddAt(selectedNode.Index, (TreeNode)selectedNode.Tag);
				this.SelectedNode = selectedNode;
				this.btnApply.Enabled = true;
			}

			// Token: 0x060003FB RID: 1019 RVA: 0x00013654 File Offset: 0x00012654
			private void UpButton_click(object sender, EventArgs e)
			{
				TreeNode selectedNode = this.SelectedNode;
				TreeNode prevNode = selectedNode.PrevNode;
				TreeNodeCollection nodes;
				TreeNodeCollection treeNodeCollection;
				if (selectedNode.Parent != null)
				{
					nodes = selectedNode.Parent.Nodes;
					treeNodeCollection = ((TreeNode)selectedNode.Tag).GetSiblingNodeCollection();
				}
				else
				{
					nodes = this.tvNodes.Nodes;
					treeNodeCollection = this.tvWebNodes.Nodes;
				}
				((TreeNode)selectedNode.Tag).Remove();
				selectedNode.Remove();
				nodes.Insert(prevNode.Index, selectedNode);
				treeNodeCollection.AddAt(selectedNode.Index, (TreeNode)selectedNode.Tag);
				this.SelectedNode = selectedNode;
				this.btnApply.Enabled = true;
			}

			// Token: 0x060003FC RID: 1020 RVA: 0x000136FC File Offset: 0x000126FC
			private void LeftButton_click(object sender, EventArgs e)
			{
				TreeNode selectedNode = this.SelectedNode;
				TreeNode parent = selectedNode.Parent;
				TreeNodeCollection nodes;
				TreeNodeCollection nodes2;
				if (parent.Parent != null)
				{
					nodes = parent.Parent.Nodes;
					nodes2 = ((TreeNode)((TreeNode)parent.Tag).Parent).Nodes;
				}
				else
				{
					nodes = this.tvNodes.Nodes;
					nodes2 = this.tvWebNodes.Nodes;
				}
				((TreeNode)selectedNode.Tag).Remove();
				selectedNode.Remove();
				nodes.Insert(parent.Index + 1, selectedNode);
				nodes2.AddAt(selectedNode.Index, (TreeNode)selectedNode.Tag);
				this.SelectedNode = selectedNode;
				this.btnApply.Enabled = true;
			}

			// Token: 0x060003FD RID: 1021 RVA: 0x000137B0 File Offset: 0x000127B0
			private void RightButton_click(object sender, EventArgs e)
			{
				TreeNode selectedNode = this.SelectedNode;
				TreeNode prevNode = selectedNode.PrevNode;
				((TreeNode)selectedNode.Tag).Remove();
				TreeNodeCollection nodes = prevNode.Nodes;
				TreeNodeCollection nodes2 = ((TreeNode)prevNode.Tag).Nodes;
				selectedNode.Remove();
				nodes.Add(selectedNode);
				nodes2.Add((TreeNode)selectedNode.Tag);
				this.SelectedNode = selectedNode;
				this.btnApply.Enabled = true;
			}

			// Token: 0x040000A0 RID: 160
			private int nextNode = 0;

			// Token: 0x040000A1 RID: 161
			private Container components = new Container();

			// Token: 0x040000A2 RID: 162
			private TreeView tvNodes = new TreeView();

			// Token: 0x040000A3 RID: 163
			private TreeView tvWebNodes = new TreeView();

			// Token: 0x040000A4 RID: 164
			private Button btnAddChild = new Button();

			// Token: 0x040000A5 RID: 165
			private Button btnOK = new Button();

			// Token: 0x040000A6 RID: 166
			private Button btnApply = new Button();

			// Token: 0x040000A7 RID: 167
			private Button btnCancel = new Button();

			// Token: 0x040000A8 RID: 168
			private Button btnDelete = new Button();

			// Token: 0x040000A9 RID: 169
			private Button btnAddRoot = new Button();

			// Token: 0x040000AA RID: 170
			private Button upButton = new Button();

			// Token: 0x040000AB RID: 171
			private Button downButton = new Button();

			// Token: 0x040000AC RID: 172
			private Button leftButton = new Button();

			// Token: 0x040000AD RID: 173
			private Button rightButton = new Button();

			// Token: 0x040000AE RID: 174
			private Label lblNodes = new Label();

			// Token: 0x040000AF RID: 175
			private Label lblProp = new Label();

			// Token: 0x040000B0 RID: 176
			private GroupBox groupBox1 = new GroupBox();

			// Token: 0x040000B1 RID: 177
			private PropertyGrid propGrid = new PropertyGrid();

			// Token: 0x040000B2 RID: 178
			private object NextNodeKey = new object();
		}
	}
}
