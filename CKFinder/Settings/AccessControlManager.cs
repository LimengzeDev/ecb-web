using System;
using System.Collections;
using System.Web;

namespace CKFinder.Settings
{
	// Token: 0x02000013 RID: 19
	public class AccessControlManager
	{
		// Token: 0x0600007E RID: 126 RVA: 0x000045CE File Offset: 0x000035CE
		public AccessControlManager()
		{
			this._AclEntries = new ArrayList();
			this._ComputedAclEntries = new Hashtable();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000045F0 File Offset: 0x000035F0
		public AccessControl Add()
		{
			AccessControl accessControl = new AccessControl();
			this._AclEntries.Add(accessControl);
			return accessControl;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004618 File Offset: 0x00003618
		private void ComputeAclEntries()
		{
			for (int i = 0; i < this._AclEntries.Count; i++)
			{
				AccessControl accessControl = (AccessControl)this._AclEntries[i];
				string folder = accessControl.Folder;
				string internalKey = accessControl.GetInternalKey();
				int num = accessControl.GetAllowedMask();
				int num2 = accessControl.GetDeniedMask();
				if (this._ComputedAclEntries.ContainsKey(folder))
				{
					if (((Hashtable)this._ComputedAclEntries[folder]).ContainsKey(internalKey))
					{
						int[] array = (int[])((Hashtable)this._ComputedAclEntries[folder])[internalKey];
						num |= array[0];
						num2 |= array[1];
					}
				}
				else
				{
					this._ComputedAclEntries[folder] = new Hashtable(1);
				}
				((Hashtable)this._ComputedAclEntries[folder])[internalKey] = new int[]
				{
					num,
					num2
				};
			}
			this._IsAclEntriesComputed = true;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004730 File Offset: 0x00003730
		public int GetComputedMask(string resourceType, string folderPath)
		{
			if (!this._IsAclEntriesComputed)
			{
				this.ComputeAclEntries();
			}
			int num = 0;
			string text = null;
			try
			{
				if (ConfigFile.Current.RoleSessionVar.Length > 0 && HttpContext.Current.Session != null)
				{
					text = (HttpContext.Current.Session[ConfigFile.Current.RoleSessionVar] as string);
				}
				if (text != null && text.Length == 0)
				{
					text = null;
				}
			}
			catch
			{
				text = null;
			}
			folderPath = folderPath.Trim(new char[]
			{
				'/'
			});
			string[] array = folderPath.Split(new char[]
			{
				'/'
			});
			string text2 = "/";
			int i = -1;
			while (i < array.Length)
			{
				if (i < 0)
				{
					goto IL_12B;
				}
				if (array[i].Length != 0)
				{
					if (this._ComputedAclEntries.ContainsKey(text2 + "*/"))
					{
						num = this.MergePathComputedMask(num, resourceType, text, text2 + "*/");
					}
					text2 = text2 + array[i] + "/";
					goto IL_12B;
				}
				IL_14C:
				i++;
				continue;
				IL_12B:
				if (this._ComputedAclEntries.ContainsKey(text2))
				{
					num = this.MergePathComputedMask(num, resourceType, text, text2);
				}
				goto IL_14C;
			}
			return num;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000048B8 File Offset: 0x000038B8
		private int MergePathComputedMask(int currentMask, string resourceType, string userRole, string path)
		{
			Hashtable hashtable = (Hashtable)this._ComputedAclEntries[path];
			string[] array = new string[(userRole != null) ? 4 : 2];
			array[0] = "*#@#*";
			array[1] = "*#@#" + resourceType;
			if (userRole != null)
			{
				array[2] = userRole + "#@#*";
				array[3] = userRole + "#@#" + resourceType;
			}
			foreach (string key in array)
			{
				if (hashtable.ContainsKey(key))
				{
					int[] array2 = (int[])hashtable[key];
					currentMask |= array2[0];
					currentMask ^= (currentMask & array2[1]);
				}
			}
			return currentMask;
		}

		// Token: 0x04000064 RID: 100
		private ArrayList _AclEntries;

		// Token: 0x04000065 RID: 101
		private bool _IsAclEntriesComputed;

		// Token: 0x04000066 RID: 102
		private Hashtable _ComputedAclEntries;
	}
}
