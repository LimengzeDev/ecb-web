using System;
using System.Collections;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200002C RID: 44
	internal class CanonicalXmlNodeList : XmlNodeList, IList, ICollection, IEnumerable
	{
		// Token: 0x0600011A RID: 282 RVA: 0x00006064 File Offset: 0x00004264
		internal CanonicalXmlNodeList()
		{
			this.m_nodeArray = new ArrayList();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006077 File Offset: 0x00004277
		public override XmlNode Item(int index)
		{
			return (XmlNode)this.m_nodeArray[index];
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000608A File Offset: 0x0000428A
		public override IEnumerator GetEnumerator()
		{
			return this.m_nodeArray.GetEnumerator();
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00006097 File Offset: 0x00004297
		public override int Count
		{
			get
			{
				return this.m_nodeArray.Count;
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000060A4 File Offset: 0x000042A4
		public int Add(object value)
		{
			if (!(value is XmlNode))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "node");
			}
			return this.m_nodeArray.Add(value);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000060CF File Offset: 0x000042CF
		public void Clear()
		{
			this.m_nodeArray.Clear();
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000060DC File Offset: 0x000042DC
		public bool Contains(object value)
		{
			return this.m_nodeArray.Contains(value);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000060EA File Offset: 0x000042EA
		public int IndexOf(object value)
		{
			return this.m_nodeArray.IndexOf(value);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000060F8 File Offset: 0x000042F8
		public void Insert(int index, object value)
		{
			if (!(value is XmlNode))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
			}
			this.m_nodeArray.Insert(index, value);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00006124 File Offset: 0x00004324
		public void Remove(object value)
		{
			this.m_nodeArray.Remove(value);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00006132 File Offset: 0x00004332
		public void RemoveAt(int index)
		{
			this.m_nodeArray.RemoveAt(index);
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00006140 File Offset: 0x00004340
		public bool IsFixedSize
		{
			get
			{
				return this.m_nodeArray.IsFixedSize;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000614D File Offset: 0x0000434D
		public bool IsReadOnly
		{
			get
			{
				return this.m_nodeArray.IsReadOnly;
			}
		}

		// Token: 0x17000030 RID: 48
		object IList.this[int index]
		{
			get
			{
				return this.m_nodeArray[index];
			}
			set
			{
				if (!(value is XmlNode))
				{
					throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
				}
				this.m_nodeArray[index] = value;
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00006194 File Offset: 0x00004394
		public void CopyTo(Array array, int index)
		{
			this.m_nodeArray.CopyTo(array, index);
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600012A RID: 298 RVA: 0x000061A3 File Offset: 0x000043A3
		public object SyncRoot
		{
			get
			{
				return this.m_nodeArray.SyncRoot;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600012B RID: 299 RVA: 0x000061B0 File Offset: 0x000043B0
		public bool IsSynchronized
		{
			get
			{
				return this.m_nodeArray.IsSynchronized;
			}
		}

		// Token: 0x0400039F RID: 927
		private ArrayList m_nodeArray;
	}
}
