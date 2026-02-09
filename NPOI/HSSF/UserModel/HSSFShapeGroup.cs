using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.DDF;
using NPOI.HSSF.Record;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003B5 RID: 949
	public class HSSFShapeGroup : HSSFShape, HSSFShapeContainer, IEnumerable<HSSFShape>, IEnumerable
	{
		// Token: 0x060024D6 RID: 9430 RVA: 0x000764D0 File Offset: 0x000746D0
		public HSSFShapeGroup(EscherContainerRecord spgrContainer, ObjRecord objRecord) : base(spgrContainer, objRecord)
		{
			EscherContainerRecord escherContainerRecord = spgrContainer.ChildContainers[0];
			this._spgrRecord = (EscherSpgrRecord)escherContainerRecord.GetChild(0);
			foreach (EscherRecord escherRecord in escherContainerRecord.ChildRecords)
			{
				short recordId = escherRecord.RecordId;
				if (recordId != -4087)
				{
					switch (recordId)
					{
					case -4081:
						this.anchor = new HSSFChildAnchor((EscherChildAnchorRecord)escherRecord);
						break;
					case -4080:
						this.anchor = new HSSFClientAnchor((EscherClientAnchorRecord)escherRecord);
						break;
					}
				}
			}
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x00076598 File Offset: 0x00074798
		public HSSFShapeGroup(HSSFShape parent, HSSFAnchor anchor) : base(parent, anchor)
		{
			this._spgrRecord = (EscherSpgrRecord)((EscherContainerRecord)base.GetEscherContainer().GetChild(0)).GetChildById(-4087);
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x000765D4 File Offset: 0x000747D4
		protected override EscherContainerRecord CreateSpContainer()
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			EscherContainerRecord escherContainerRecord2 = new EscherContainerRecord();
			EscherSpgrRecord escherSpgrRecord = new EscherSpgrRecord();
			EscherSpRecord escherSpRecord = new EscherSpRecord();
			EscherOptRecord escherOptRecord = new EscherOptRecord();
			EscherClientDataRecord escherClientDataRecord = new EscherClientDataRecord();
			escherContainerRecord.RecordId = -4093;
			escherContainerRecord.Options = 15;
			escherContainerRecord2.RecordId = -4092;
			escherContainerRecord2.Options = 15;
			escherSpgrRecord.RecordId = -4087;
			escherSpgrRecord.Options = 1;
			escherSpgrRecord.RectX1 = 0;
			escherSpgrRecord.RectY1 = 0;
			escherSpgrRecord.RectX2 = 1023;
			escherSpgrRecord.RectY2 = 255;
			escherSpRecord.RecordId = -4086;
			escherSpRecord.Options = 2;
			if (base.Anchor is HSSFClientAnchor)
			{
				escherSpRecord.Flags = 513;
			}
			else
			{
				escherSpRecord.Flags = 515;
			}
			escherOptRecord.RecordId = -4085;
			escherOptRecord.Options = 35;
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(127, 262148));
			escherOptRecord.AddEscherProperty(new EscherBoolProperty(959, 524288));
			EscherRecord escherAnchor = base.Anchor.GetEscherAnchor();
			escherClientDataRecord.RecordId = -4079;
			escherClientDataRecord.Options = 0;
			escherContainerRecord.AddChildRecord(escherContainerRecord2);
			escherContainerRecord2.AddChildRecord(escherSpgrRecord);
			escherContainerRecord2.AddChildRecord(escherSpRecord);
			escherContainerRecord2.AddChildRecord(escherOptRecord);
			escherContainerRecord2.AddChildRecord(escherAnchor);
			escherContainerRecord2.AddChildRecord(escherClientDataRecord);
			return escherContainerRecord;
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x00076728 File Offset: 0x00074928
		protected override ObjRecord CreateObjRecord()
		{
			ObjRecord objRecord = new ObjRecord();
			CommonObjectDataSubRecord commonObjectDataSubRecord = new CommonObjectDataSubRecord();
			commonObjectDataSubRecord.ObjectType = CommonObjectType.Group;
			commonObjectDataSubRecord.IsLocked = true;
			commonObjectDataSubRecord.IsPrintable = true;
			commonObjectDataSubRecord.IsAutoFill = true;
			commonObjectDataSubRecord.IsAutoline = true;
			GroupMarkerSubRecord o = new GroupMarkerSubRecord();
			EndSubRecord o2 = new EndSubRecord();
			objRecord.AddSubRecord(commonObjectDataSubRecord);
			objRecord.AddSubRecord(o);
			objRecord.AddSubRecord(o2);
			return objRecord;
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x00076788 File Offset: 0x00074988
		internal override void AfterRemove(HSSFPatriarch patriarch)
		{
			patriarch.GetBoundAggregate().RemoveShapeToObjRecord(base.GetEscherContainer().ChildContainers[0].GetChildById(-4079));
			for (int i = 0; i < this.shapes.Count; i++)
			{
				HSSFShape hssfshape = this.shapes[i];
				this.RemoveShape(hssfshape);
				hssfshape.AfterRemove(base.Patriarch);
			}
			this.shapes.Clear();
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x00076800 File Offset: 0x00074A00
		private void OnCreate(HSSFShape shape)
		{
			if (base.Patriarch != null)
			{
				EscherContainerRecord escherContainer = shape.GetEscherContainer();
				int shapeId = base.Patriarch.NewShapeId();
				shape.ShapeId = shapeId;
				base.GetEscherContainer().AddChildRecord(escherContainer);
				shape.AfterInsert(base.Patriarch);
				EscherSpRecord escherSpRecord;
				if (shape is HSSFShapeGroup)
				{
					escherSpRecord = (EscherSpRecord)shape.GetEscherContainer().ChildContainers[0].GetChildById(-4086);
				}
				else
				{
					escherSpRecord = (EscherSpRecord)shape.GetEscherContainer().GetChildById(-4086);
				}
				escherSpRecord.Flags |= 2;
			}
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x0007689C File Offset: 0x00074A9C
		public HSSFShapeGroup CreateGroup(HSSFChildAnchor anchor)
		{
			HSSFShapeGroup hssfshapeGroup = new HSSFShapeGroup(this, anchor);
			hssfshapeGroup.Parent = this;
			hssfshapeGroup.Anchor = anchor;
			this.shapes.Add(hssfshapeGroup);
			this.OnCreate(hssfshapeGroup);
			return hssfshapeGroup;
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x000768D3 File Offset: 0x00074AD3
		public void AddShape(HSSFShape shape)
		{
			shape.Patriarch = base.Patriarch;
			shape.Parent = this;
			this.shapes.Add(shape);
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x000768F4 File Offset: 0x00074AF4
		public HSSFSimpleShape CreateShape(HSSFChildAnchor anchor)
		{
			HSSFSimpleShape hssfsimpleShape = new HSSFSimpleShape(this, anchor);
			hssfsimpleShape.Parent = this;
			hssfsimpleShape.Anchor = anchor;
			this.shapes.Add(hssfsimpleShape);
			this.OnCreate(hssfsimpleShape);
			EscherSpRecord escherSpRecord = (EscherSpRecord)hssfsimpleShape.GetEscherContainer().GetChildById(-4086);
			if (hssfsimpleShape.Anchor.IsHorizontallyFlipped)
			{
				escherSpRecord.Flags |= 64;
			}
			if (hssfsimpleShape.Anchor.IsVerticallyFlipped)
			{
				escherSpRecord.Flags |= 128;
			}
			return hssfsimpleShape;
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x0007697C File Offset: 0x00074B7C
		public HSSFTextbox CreateTextbox(HSSFChildAnchor anchor)
		{
			HSSFTextbox hssftextbox = new HSSFTextbox(this, anchor);
			hssftextbox.Parent = this;
			hssftextbox.Anchor = anchor;
			this.shapes.Add(hssftextbox);
			this.OnCreate(hssftextbox);
			return hssftextbox;
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x000769B4 File Offset: 0x00074BB4
		public HSSFPolygon CreatePolygon(HSSFChildAnchor anchor)
		{
			HSSFPolygon hssfpolygon = new HSSFPolygon(this, anchor);
			hssfpolygon.Parent = this;
			hssfpolygon.Anchor = anchor;
			this.shapes.Add(hssfpolygon);
			this.OnCreate(hssfpolygon);
			return hssfpolygon;
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000769EC File Offset: 0x00074BEC
		public HSSFPicture CreatePicture(HSSFChildAnchor anchor, int pictureIndex)
		{
			HSSFPicture hssfpicture = new HSSFPicture(this, anchor);
			hssfpicture.Parent = this;
			hssfpicture.Anchor = anchor;
			hssfpicture.PictureIndex = pictureIndex;
			this.shapes.Add(hssfpicture);
			this.OnCreate(hssfpicture);
			EscherSpRecord escherSpRecord = (EscherSpRecord)hssfpicture.GetEscherContainer().GetChildById(-4086);
			if (hssfpicture.Anchor.IsHorizontallyFlipped)
			{
				escherSpRecord.Flags |= 64;
			}
			if (hssfpicture.Anchor.IsVerticallyFlipped)
			{
				escherSpRecord.Flags |= 128;
			}
			return hssfpicture;
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x060024E2 RID: 9442 RVA: 0x00076A7B File Offset: 0x00074C7B
		public IList<HSSFShape> Children
		{
			get
			{
				return this.shapes;
			}
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x00076A83 File Offset: 0x00074C83
		public void SetCoordinates(int x1, int y1, int x2, int y2)
		{
			this._spgrRecord.RectX1 = x1;
			this._spgrRecord.RectX2 = x2;
			this._spgrRecord.RectY1 = y1;
			this._spgrRecord.RectY2 = y2;
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x00076AB8 File Offset: 0x00074CB8
		public void Clear()
		{
			List<HSSFShape> list = new List<HSSFShape>(this.shapes);
			foreach (HSSFShape shape in list)
			{
				this.RemoveShape(shape);
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x060024E5 RID: 9445 RVA: 0x00076B14 File Offset: 0x00074D14
		public int X1
		{
			get
			{
				return this._spgrRecord.RectX1;
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x060024E6 RID: 9446 RVA: 0x00076B21 File Offset: 0x00074D21
		public int Y1
		{
			get
			{
				return this._spgrRecord.RectY1;
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x060024E7 RID: 9447 RVA: 0x00076B2E File Offset: 0x00074D2E
		public int X2
		{
			get
			{
				return this._spgrRecord.RectX2;
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x00076B3B File Offset: 0x00074D3B
		public int Y2
		{
			get
			{
				return this._spgrRecord.RectY2;
			}
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x060024E9 RID: 9449 RVA: 0x00076B48 File Offset: 0x00074D48
		public override int CountOfAllChildren
		{
			get
			{
				int num = this.shapes.Count;
				foreach (object obj in this.shapes)
				{
					HSSFShape hssfshape = (HSSFShape)obj;
					num += hssfshape.CountOfAllChildren;
				}
				return num;
			}
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x00076B94 File Offset: 0x00074D94
		internal override void AfterInsert(HSSFPatriarch patriarch)
		{
			EscherAggregate boundAggregate = patriarch.GetBoundAggregate();
			EscherContainerRecord escherContainerRecord = (EscherContainerRecord)base.GetEscherContainer().GetChildById(-4092);
			boundAggregate.AssociateShapeToObjRecord(escherContainerRecord.GetChildById(-4079), base.GetObjRecord());
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x060024EB RID: 9451 RVA: 0x00076BD8 File Offset: 0x00074DD8
		// (set) Token: 0x060024EC RID: 9452 RVA: 0x00076C10 File Offset: 0x00074E10
		public override int ShapeId
		{
			get
			{
				EscherContainerRecord escherContainerRecord = (EscherContainerRecord)base.GetEscherContainer().GetChildById(-4092);
				return ((EscherSpRecord)escherContainerRecord.GetChildById(-4086)).ShapeId;
			}
			set
			{
				EscherContainerRecord escherContainerRecord = (EscherContainerRecord)base.GetEscherContainer().GetChildById(-4092);
				EscherSpRecord escherSpRecord = (EscherSpRecord)escherContainerRecord.GetChildById(-4086);
				escherSpRecord.ShapeId = value;
				CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)base.GetObjRecord().SubRecords[0];
				commonObjectDataSubRecord.ObjectId = (int)((short)(value % 1024));
			}
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x00076C70 File Offset: 0x00074E70
		internal override HSSFShape CloneShape()
		{
			throw new NotImplementedException("Use method cloneShape(HSSFPatriarch patriarch)");
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x00076C7C File Offset: 0x00074E7C
		internal HSSFShape CloneShape(HSSFPatriarch patriarch)
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			escherContainerRecord.RecordId = -4093;
			escherContainerRecord.Options = 15;
			EscherContainerRecord escherContainerRecord2 = new EscherContainerRecord();
			EscherContainerRecord escherContainerRecord3 = (EscherContainerRecord)base.GetEscherContainer().GetChildById(-4092);
			byte[] data = escherContainerRecord3.Serialize();
			escherContainerRecord2.FillFields(data, 0, new DefaultEscherRecordFactory());
			escherContainerRecord.AddChildRecord(escherContainerRecord2);
			ObjRecord objRecord = null;
			if (base.GetObjRecord() != null)
			{
				objRecord = (ObjRecord)base.GetObjRecord().CloneViaReserialise();
			}
			HSSFShapeGroup hssfshapeGroup = new HSSFShapeGroup(escherContainerRecord, objRecord);
			hssfshapeGroup.Patriarch = patriarch;
			foreach (HSSFShape hssfshape in this.Children)
			{
				HSSFShape shape;
				if (hssfshape is HSSFShapeGroup)
				{
					shape = ((HSSFShapeGroup)hssfshape).CloneShape(patriarch);
				}
				else
				{
					shape = hssfshape.CloneShape();
				}
				hssfshapeGroup.AddShape(shape);
				hssfshapeGroup.OnCreate(shape);
			}
			return hssfshapeGroup;
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x00076D80 File Offset: 0x00074F80
		public bool RemoveShape(HSSFShape shape)
		{
			bool flag = base.GetEscherContainer().RemoveChildRecord(shape.GetEscherContainer());
			if (flag)
			{
				shape.AfterRemove(base.Patriarch);
				this.shapes.Remove(shape);
			}
			return flag;
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x00076DBC File Offset: 0x00074FBC
		public IEnumerator<HSSFShape> GetEnumerator()
		{
			return this.shapes.GetEnumerator();
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x00076DCE File Offset: 0x00074FCE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.shapes.GetEnumerator();
		}

		// Token: 0x04001279 RID: 4729
		private List<HSSFShape> shapes = new List<HSSFShape>();

		// Token: 0x0400127A RID: 4730
		private EscherSpgrRecord _spgrRecord;
	}
}
