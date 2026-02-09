using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NPOI.HPSF.Wellknown;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000145 RID: 325
	[Serializable]
	public abstract class SpecialPropertySet : MutablePropertySet
	{
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600092A RID: 2346
		public abstract PropertyIDMap PropertySetIDMap { get; }

		// Token: 0x0600092B RID: 2347 RVA: 0x00025468 File Offset: 0x00023668
		public SpecialPropertySet(PropertySet ps)
		{
			this.delegate1 = new MutablePropertySet(ps);
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0002547C File Offset: 0x0002367C
		public SpecialPropertySet(MutablePropertySet ps)
		{
			this.delegate1 = ps;
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0002548B File Offset: 0x0002368B
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x00025498 File Offset: 0x00023698
		public override int ByteOrder
		{
			get
			{
				return this.delegate1.ByteOrder;
			}
			set
			{
				this.delegate1.ByteOrder = value;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x000254A6 File Offset: 0x000236A6
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x000254B3 File Offset: 0x000236B3
		public override int Format
		{
			get
			{
				return this.delegate1.Format;
			}
			set
			{
				this.delegate1.Format = value;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x000254C1 File Offset: 0x000236C1
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x000254CE File Offset: 0x000236CE
		public override ClassID ClassID
		{
			get
			{
				return this.delegate1.ClassID;
			}
			set
			{
				this.delegate1.ClassID = value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x000254DC File Offset: 0x000236DC
		public override int SectionCount
		{
			get
			{
				return this.delegate1.SectionCount;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x000254E9 File Offset: 0x000236E9
		public override List<Section> Sections
		{
			get
			{
				return this.delegate1.Sections;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x000254F6 File Offset: 0x000236F6
		public override bool IsSummaryInformation
		{
			get
			{
				return this.delegate1.IsSummaryInformation;
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00025503 File Offset: 0x00023703
		public override Stream ToInputStream()
		{
			return this.delegate1.ToInputStream();
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00025510 File Offset: 0x00023710
		public override bool IsDocumentSummaryInformation
		{
			get
			{
				return this.delegate1.IsDocumentSummaryInformation;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0002551D File Offset: 0x0002371D
		public override Section FirstSection
		{
			get
			{
				return this.delegate1.FirstSection;
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0002552A File Offset: 0x0002372A
		public override void AddSection(Section section)
		{
			this.delegate1.AddSection(section);
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00025538 File Offset: 0x00023738
		public override void ClearSections()
		{
			this.delegate1.ClearSections();
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00025553 File Offset: 0x00023753
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x00025545 File Offset: 0x00023745
		public override int OSVersion
		{
			get
			{
				return this.delegate1.OSVersion;
			}
			set
			{
				this.delegate1.OSVersion = value;
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00025560 File Offset: 0x00023760
		public override void Write(DirectoryEntry dir, string name)
		{
			this.delegate1.Write(dir, name);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0002556F File Offset: 0x0002376F
		public override void Write(Stream out1)
		{
			this.delegate1.Write(out1);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0002557D File Offset: 0x0002377D
		public override bool Equals(object o)
		{
			return this.delegate1.Equals(o);
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x0002558B File Offset: 0x0002378B
		public override Property[] Properties
		{
			get
			{
				return this.delegate1.Properties;
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00025598 File Offset: 0x00023798
		public override object GetProperty(int id)
		{
			return this.delegate1.GetProperty(id);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000255A6 File Offset: 0x000237A6
		public override bool GetPropertyBooleanValue(int id)
		{
			return this.delegate1.GetPropertyBooleanValue(id);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000255B4 File Offset: 0x000237B4
		public override int GetPropertyIntValue(int id)
		{
			return this.delegate1.GetPropertyIntValue(id);
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x000255C4 File Offset: 0x000237C4
		protected string GetPropertyStringValue(int propertyId)
		{
			object property = this.GetProperty(propertyId);
			return SpecialPropertySet.GetPropertyStringValue(property);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x000255E0 File Offset: 0x000237E0
		protected static string GetPropertyStringValue(object propertyValue)
		{
			if (propertyValue == null)
			{
				return null;
			}
			if (propertyValue is string)
			{
				return (string)propertyValue;
			}
			if (!(propertyValue is byte[]))
			{
				return propertyValue.ToString();
			}
			byte[] array = (byte[])propertyValue;
			if (array.Length == 0)
			{
				return "";
			}
			if (array.Length == 1)
			{
				return array[0].ToString();
			}
			if (array.Length == 2)
			{
				return LittleEndian.GetUShort(array).ToString();
			}
			if (array.Length == 4)
			{
				return LittleEndian.GetUInt(array).ToString();
			}
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002566A File Offset: 0x0002386A
		public override int GetHashCode()
		{
			return this.delegate1.GetHashCode();
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x00025677 File Offset: 0x00023877
		public override string ToString()
		{
			return this.delegate1.ToString();
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x00025684 File Offset: 0x00023884
		public override bool WasNull
		{
			get
			{
				return this.delegate1.WasNull;
			}
		}

		// Token: 0x040006ED RID: 1773
		private MutablePropertySet delegate1;
	}
}
