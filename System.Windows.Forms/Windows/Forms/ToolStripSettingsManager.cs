using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;

namespace System.Windows.Forms
{
	// Token: 0x020003F2 RID: 1010
	internal class ToolStripSettingsManager
	{
		// Token: 0x060043FD RID: 17405 RVA: 0x001225BE File Offset: 0x001207BE
		internal ToolStripSettingsManager(Form owner, string formKey)
		{
			this.form = owner;
			this.formKey = formKey;
		}

		// Token: 0x060043FE RID: 17406 RVA: 0x001225D4 File Offset: 0x001207D4
		internal void Load()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.FindToolStrips(true, this.form.Controls))
			{
				ToolStrip toolStrip = (ToolStrip)obj;
				if (toolStrip != null && !string.IsNullOrEmpty(toolStrip.Name))
				{
					ToolStripSettings toolStripSettings = new ToolStripSettings(this.GetSettingsKey(toolStrip));
					if (!toolStripSettings.IsDefault)
					{
						arrayList.Add(new ToolStripSettingsManager.SettingsStub(toolStripSettings));
					}
				}
			}
			this.ApplySettings(arrayList);
		}

		// Token: 0x060043FF RID: 17407 RVA: 0x0012267C File Offset: 0x0012087C
		internal void Save()
		{
			foreach (object obj in this.FindToolStrips(true, this.form.Controls))
			{
				ToolStrip toolStrip = (ToolStrip)obj;
				if (toolStrip != null && !string.IsNullOrEmpty(toolStrip.Name))
				{
					ToolStripSettings toolStripSettings = new ToolStripSettings(this.GetSettingsKey(toolStrip));
					ToolStripSettingsManager.SettingsStub settingsStub = new ToolStripSettingsManager.SettingsStub(toolStrip);
					toolStripSettings.ItemOrder = settingsStub.ItemOrder;
					toolStripSettings.Name = settingsStub.Name;
					toolStripSettings.Location = settingsStub.Location;
					toolStripSettings.Size = settingsStub.Size;
					toolStripSettings.ToolStripPanelName = settingsStub.ToolStripPanelName;
					toolStripSettings.Visible = settingsStub.Visible;
					toolStripSettings.Save();
				}
			}
		}

		// Token: 0x06004400 RID: 17408 RVA: 0x00122754 File Offset: 0x00120954
		internal static string GetItemOrder(ToolStrip toolStrip)
		{
			StringBuilder stringBuilder = new StringBuilder(toolStrip.Items.Count);
			for (int i = 0; i < toolStrip.Items.Count; i++)
			{
				stringBuilder.Append((toolStrip.Items[i].Name == null) ? "null" : toolStrip.Items[i].Name);
				if (i != toolStrip.Items.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004401 RID: 17409 RVA: 0x001227DC File Offset: 0x001209DC
		private void ApplySettings(ArrayList toolStripSettingsToApply)
		{
			if (toolStripSettingsToApply.Count == 0)
			{
				return;
			}
			this.SuspendAllLayout(this.form);
			Dictionary<string, ToolStrip> itemLocationHash = this.BuildItemOriginationHash();
			Dictionary<object, List<ToolStripSettingsManager.SettingsStub>> dictionary = new Dictionary<object, List<ToolStripSettingsManager.SettingsStub>>();
			foreach (object obj in toolStripSettingsToApply)
			{
				ToolStripSettingsManager.SettingsStub settingsStub = (ToolStripSettingsManager.SettingsStub)obj;
				object obj2 = (!string.IsNullOrEmpty(settingsStub.ToolStripPanelName)) ? settingsStub.ToolStripPanelName : null;
				if (obj2 == null)
				{
					if (!string.IsNullOrEmpty(settingsStub.Name))
					{
						ToolStrip toolStrip = ToolStripManager.FindToolStrip(this.form, settingsStub.Name);
						this.ApplyToolStripSettings(toolStrip, settingsStub, itemLocationHash);
					}
				}
				else
				{
					if (!dictionary.ContainsKey(obj2))
					{
						dictionary[obj2] = new List<ToolStripSettingsManager.SettingsStub>();
					}
					dictionary[obj2].Add(settingsStub);
				}
			}
			ArrayList arrayList = this.FindToolStripPanels(true, this.form.Controls);
			foreach (object obj3 in arrayList)
			{
				ToolStripPanel toolStripPanel = (ToolStripPanel)obj3;
				foreach (object obj4 in toolStripPanel.Controls)
				{
					Control control = (Control)obj4;
					control.Visible = false;
				}
				string text = toolStripPanel.Name;
				if (string.IsNullOrEmpty(text) && toolStripPanel.Parent is ToolStripContainer && !string.IsNullOrEmpty(toolStripPanel.Parent.Name))
				{
					text = toolStripPanel.Parent.Name + "." + toolStripPanel.Dock.ToString();
				}
				toolStripPanel.BeginInit();
				if (dictionary.ContainsKey(text))
				{
					List<ToolStripSettingsManager.SettingsStub> list = dictionary[text];
					if (list != null)
					{
						foreach (ToolStripSettingsManager.SettingsStub settingsStub2 in list)
						{
							if (!string.IsNullOrEmpty(settingsStub2.Name))
							{
								ToolStrip toolStrip2 = ToolStripManager.FindToolStrip(this.form, settingsStub2.Name);
								this.ApplyToolStripSettings(toolStrip2, settingsStub2, itemLocationHash);
								toolStripPanel.Join(toolStrip2, settingsStub2.Location);
							}
						}
					}
				}
				toolStripPanel.EndInit();
			}
			this.ResumeAllLayout(this.form, true);
		}

		// Token: 0x06004402 RID: 17410 RVA: 0x00122AB4 File Offset: 0x00120CB4
		private void ApplyToolStripSettings(ToolStrip toolStrip, ToolStripSettingsManager.SettingsStub settings, Dictionary<string, ToolStrip> itemLocationHash)
		{
			if (toolStrip != null)
			{
				toolStrip.Visible = settings.Visible;
				toolStrip.Size = settings.Size;
				string itemOrder = settings.ItemOrder;
				if (!string.IsNullOrEmpty(itemOrder))
				{
					string[] array = itemOrder.Split(new char[]
					{
						','
					});
					Regex regex = new Regex("(\\S+)");
					int num = 0;
					while (num < toolStrip.Items.Count && num < array.Length)
					{
						Match match = regex.Match(array[num]);
						if (match != null && match.Success)
						{
							string value = match.Value;
							if (!string.IsNullOrEmpty(value) && itemLocationHash.ContainsKey(value))
							{
								toolStrip.Items.Insert(num, itemLocationHash[value].Items[value]);
							}
						}
						num++;
					}
				}
			}
		}

		// Token: 0x06004403 RID: 17411 RVA: 0x00122B80 File Offset: 0x00120D80
		private Dictionary<string, ToolStrip> BuildItemOriginationHash()
		{
			ArrayList arrayList = this.FindToolStrips(true, this.form.Controls);
			Dictionary<string, ToolStrip> dictionary = new Dictionary<string, ToolStrip>();
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					ToolStrip toolStrip = (ToolStrip)obj;
					foreach (object obj2 in toolStrip.Items)
					{
						ToolStripItem toolStripItem = (ToolStripItem)obj2;
						if (!string.IsNullOrEmpty(toolStripItem.Name))
						{
							dictionary[toolStripItem.Name] = toolStrip;
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06004404 RID: 17412 RVA: 0x00122C58 File Offset: 0x00120E58
		private ArrayList FindControls(Type baseType, bool searchAllChildren, Control.ControlCollection controlsToLookIn, ArrayList foundControls)
		{
			if (controlsToLookIn == null || foundControls == null)
			{
				return null;
			}
			try
			{
				for (int i = 0; i < controlsToLookIn.Count; i++)
				{
					if (controlsToLookIn[i] != null && baseType.IsAssignableFrom(controlsToLookIn[i].GetType()))
					{
						foundControls.Add(controlsToLookIn[i]);
					}
				}
				if (searchAllChildren)
				{
					for (int j = 0; j < controlsToLookIn.Count; j++)
					{
						if (controlsToLookIn[j] != null && !(controlsToLookIn[j] is Form) && controlsToLookIn[j].Controls != null && controlsToLookIn[j].Controls.Count > 0)
						{
							foundControls = this.FindControls(baseType, searchAllChildren, controlsToLookIn[j].Controls, foundControls);
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsCriticalException(ex))
				{
					throw;
				}
			}
			return foundControls;
		}

		// Token: 0x06004405 RID: 17413 RVA: 0x00122D34 File Offset: 0x00120F34
		private ArrayList FindToolStripPanels(bool searchAllChildren, Control.ControlCollection controlsToLookIn)
		{
			return this.FindControls(typeof(ToolStripPanel), true, this.form.Controls, new ArrayList());
		}

		// Token: 0x06004406 RID: 17414 RVA: 0x00122D57 File Offset: 0x00120F57
		private ArrayList FindToolStrips(bool searchAllChildren, Control.ControlCollection controlsToLookIn)
		{
			return this.FindControls(typeof(ToolStrip), true, this.form.Controls, new ArrayList());
		}

		// Token: 0x06004407 RID: 17415 RVA: 0x00122D7A File Offset: 0x00120F7A
		private string GetSettingsKey(ToolStrip toolStrip)
		{
			if (toolStrip != null)
			{
				return this.formKey + "." + toolStrip.Name;
			}
			return string.Empty;
		}

		// Token: 0x06004408 RID: 17416 RVA: 0x00122D9C File Offset: 0x00120F9C
		private void ResumeAllLayout(Control start, bool performLayout)
		{
			Control.ControlCollection controls = start.Controls;
			for (int i = 0; i < controls.Count; i++)
			{
				this.ResumeAllLayout(controls[i], performLayout);
			}
			start.ResumeLayout(performLayout);
		}

		// Token: 0x06004409 RID: 17417 RVA: 0x00122DD8 File Offset: 0x00120FD8
		private void SuspendAllLayout(Control start)
		{
			start.SuspendLayout();
			Control.ControlCollection controls = start.Controls;
			for (int i = 0; i < controls.Count; i++)
			{
				this.SuspendAllLayout(controls[i]);
			}
		}

		// Token: 0x040025B5 RID: 9653
		private Form form;

		// Token: 0x040025B6 RID: 9654
		private string formKey;

		// Token: 0x0200074E RID: 1870
		private struct SettingsStub
		{
			// Token: 0x06006205 RID: 25093 RVA: 0x00191CFC File Offset: 0x0018FEFC
			public SettingsStub(ToolStrip toolStrip)
			{
				this.ToolStripPanelName = string.Empty;
				ToolStripPanel toolStripPanel = toolStrip.Parent as ToolStripPanel;
				if (toolStripPanel != null)
				{
					if (!string.IsNullOrEmpty(toolStripPanel.Name))
					{
						this.ToolStripPanelName = toolStripPanel.Name;
					}
					else if (toolStripPanel.Parent is ToolStripContainer && !string.IsNullOrEmpty(toolStripPanel.Parent.Name))
					{
						this.ToolStripPanelName = toolStripPanel.Parent.Name + "." + toolStripPanel.Dock.ToString();
					}
				}
				this.Visible = toolStrip.Visible;
				this.Size = toolStrip.Size;
				this.Location = toolStrip.Location;
				this.Name = toolStrip.Name;
				this.ItemOrder = ToolStripSettingsManager.GetItemOrder(toolStrip);
			}

			// Token: 0x06006206 RID: 25094 RVA: 0x00191DC8 File Offset: 0x0018FFC8
			public SettingsStub(ToolStripSettings toolStripSettings)
			{
				this.ToolStripPanelName = toolStripSettings.ToolStripPanelName;
				this.Visible = toolStripSettings.Visible;
				this.Size = toolStripSettings.Size;
				this.Location = toolStripSettings.Location;
				this.Name = toolStripSettings.Name;
				this.ItemOrder = toolStripSettings.ItemOrder;
			}

			// Token: 0x040041A9 RID: 16809
			public bool Visible;

			// Token: 0x040041AA RID: 16810
			public string ToolStripPanelName;

			// Token: 0x040041AB RID: 16811
			public Point Location;

			// Token: 0x040041AC RID: 16812
			public Size Size;

			// Token: 0x040041AD RID: 16813
			public string ItemOrder;

			// Token: 0x040041AE RID: 16814
			public string Name;
		}
	}
}
