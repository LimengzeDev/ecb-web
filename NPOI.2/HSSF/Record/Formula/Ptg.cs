using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public abstract class Ptg : ICloneable
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00003F9C File Offset: 0x0000219C
		public static Ptg[] ReadTokens(int size, LittleEndianInput in1)
		{
			ArrayList arrayList = new ArrayList(4 + size / 2);
			int i = 0;
			ArrayList arrayList2 = null;
			while (i < size)
			{
				Ptg ptg = Ptg.CreatePtg(in1);
				if (ptg is ArrayPtg)
				{
					if (arrayList2 == null)
					{
						arrayList2 = new ArrayList(5);
					}
					arrayList2.Add(ptg);
					i += 8;
				}
				else
				{
					i += ptg.Size;
				}
				arrayList.Add(ptg);
			}
			if (i != size)
			{
				throw new Exception("Ptg array size mismatch");
			}
			if (arrayList2 != null)
			{
				for (int j = 0; j < arrayList2.Count; j++)
				{
					ArrayPtg arrayPtg = (ArrayPtg)arrayList2[j];
					arrayPtg.ReadTokenValues(in1);
				}
			}
			return Ptg.ToPtgArray(arrayList);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000403C File Offset: 0x0000223C
		public static bool DoesFormulaReferToDeletedCell(Ptg[] ptgs)
		{
			for (int i = 0; i < ptgs.Length; i++)
			{
				if (Ptg.IsDeletedCellRef(ptgs[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00004064 File Offset: 0x00002264
		private static bool IsDeletedCellRef(Ptg ptg)
		{
			return ptg == ErrPtg.REF_INVALID || ptg is DeletedArea3DPtg || ptg is DeletedRef3DPtg || ptg is AreaErrPtg || ptg is RefErrorPtg;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000409C File Offset: 0x0000229C
		public static Ptg CreatePtg(LittleEndianInput in1)
		{
			byte b = (byte)in1.ReadByte();
			if (b < 32)
			{
				return Ptg.CreateBasePtg(b, in1);
			}
			Ptg ptg = Ptg.CreateClassifiedPtg(b, in1);
			if (b > 96)
			{
				ptg.PtgClass = 64;
			}
			else if (b > 64)
			{
				ptg.PtgClass = 32;
			}
			else
			{
				ptg.PtgClass = 0;
			}
			return ptg;
		}

		// Token: 0x06000124 RID: 292
		public abstract void WriteBytes(byte[] array, int offset);

		// Token: 0x06000125 RID: 293 RVA: 0x000040EC File Offset: 0x000022EC
		private static Ptg CreateClassifiedPtg(byte id, LittleEndianInput in1)
		{
			switch ((id & 31) | 32)
			{
			case 32:
				return new ArrayPtg(in1);
			case 33:
				return new FuncPtg(in1);
			case 34:
				return new FuncVarPtg(in1);
			case 35:
				return new NamePtg(in1);
			case 36:
				return new RefPtg(in1);
			case 37:
				return new AreaPtg(in1);
			case 38:
				return new MemAreaPtg(in1);
			case 39:
				return new MemErrPtg(in1);
			case 41:
				return new MemFuncPtg(in1);
			case 42:
				return new RefErrorPtg(in1);
			case 43:
				return new AreaErrPtg(in1);
			case 44:
				return new RefNPtg(in1);
			case 45:
				return new AreaNPtg(in1);
			case 57:
				return new NameXPtg(in1);
			case 58:
				return new Ref3DPtg(in1);
			case 59:
				return new Area3DPtg(in1);
			case 60:
				return new DeletedRef3DPtg(in1);
			case 61:
				return new DeletedArea3DPtg(in1);
			}
			throw new InvalidOperationException(string.Concat(new object[]
			{
				" Unknown Ptg in Formula: 0x",
				StringUtil.ToHexString((short)id),
				" (",
				(int)id,
				")"
			}));
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00004240 File Offset: 0x00002440
		private static Ptg CreateBasePtg(byte id, LittleEndianInput in1)
		{
			switch (id)
			{
			case 0:
				return new UnknownPtg();
			case 1:
				return new ExpPtg(in1);
			case 2:
				return new TblPtg(in1);
			case 3:
				return AddPtg.instance;
			case 4:
				return SubtractPtg.instance;
			case 5:
				return MultiplyPtg.instance;
			case 6:
				return DividePtg.instance;
			case 7:
				return PowerPtg.instance;
			case 8:
				return ConcatPtg.instance;
			case 9:
				return LessThanPtg.instance;
			case 10:
				return LessEqualPtg.instance;
			case 11:
				return EqualPtg.instance;
			case 12:
				return GreaterEqualPtg.instance;
			case 13:
				return GreaterThanPtg.instance;
			case 14:
				return NotEqualPtg.instance;
			case 15:
				return IntersectionPtg.instance;
			case 16:
				return UnionPtg.instance;
			case 17:
				return RangePtg.instance;
			case 18:
				return UnaryPlusPtg.instance;
			case 19:
				return UnaryMinusPtg.instance;
			case 20:
				return PercentPtg.instance;
			case 21:
				return ParenthesisPtg.instance;
			case 22:
				return MissingArgPtg.instance;
			case 23:
				return new StringPtg(in1);
			case 25:
			case 26:
				return new AttrPtg(in1);
			case 28:
				return new ErrPtg(in1);
			case 29:
				return new BoolPtg(in1);
			case 30:
				return new IntPtg(in1);
			case 31:
				return new NumberPtg(in1);
			}
			throw new Exception("Unexpected base token id (" + id + ")");
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000043AC File Offset: 0x000025AC
		public static int GetEncodedSizeWithoutArrayData(Ptg[] ptgs)
		{
			int num = 0;
			foreach (Ptg ptg in ptgs)
			{
				if (ptg is ArrayPtg)
				{
					num += 8;
				}
				else
				{
					num += ptg.Size;
				}
			}
			return num;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000043E5 File Offset: 0x000025E5
		public Ptg Copy()
		{
			if (this is ValueOperatorPtg)
			{
				return this;
			}
			if (this is ScalarConstantPtg)
			{
				return this;
			}
			return (Ptg)this.Clone();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00004408 File Offset: 0x00002608
		public virtual object Clone()
		{
			object result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(memoryStream, this);
				memoryStream.Position = 0L;
				result = binaryFormatter.Deserialize(memoryStream);
			}
			return result;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00004458 File Offset: 0x00002658
		private static Ptg[] ToPtgArray(ArrayList l)
		{
			if (l.Count == 0)
			{
				return Ptg.EMPTY_PTG_ARRAY;
			}
			return (Ptg[])l.ToArray(typeof(Ptg));
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000448C File Offset: 0x0000268C
		public static int GetEncodedSize(Ptg[] ptgs)
		{
			int num = 0;
			for (int i = 0; i < ptgs.Length; i++)
			{
				num += ptgs[i].Size;
			}
			return num;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000044B8 File Offset: 0x000026B8
		public static int SerializePtgs(Ptg[] ptgs, byte[] array, int offset)
		{
			int num = ptgs.Length;
			LittleEndianByteArrayOutputStream littleEndianByteArrayOutputStream = new LittleEndianByteArrayOutputStream(array, offset);
			ArrayList arrayList = null;
			for (int i = 0; i < num; i++)
			{
				Ptg ptg = ptgs[i];
				ptg.Write(littleEndianByteArrayOutputStream);
				if (ptg is ArrayPtg)
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList(5);
					}
					arrayList.Add(ptg);
				}
			}
			if (arrayList != null)
			{
				for (int j = 0; j < arrayList.Count; j++)
				{
					ArrayPtg arrayPtg = (ArrayPtg)arrayList[j];
					arrayPtg.WriteTokenValueBytes(littleEndianByteArrayOutputStream);
				}
			}
			return littleEndianByteArrayOutputStream.WriteIndex - offset;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600012D RID: 301
		public abstract int Size { get; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600012E RID: 302
		public abstract bool IsBaseToken { get; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00004540 File Offset: 0x00002740
		public char RVAType
		{
			get
			{
				if (this.IsBaseToken)
				{
					return '.';
				}
				byte b = this.ptgClass;
				if (b == 0)
				{
					return 'R';
				}
				if (b == 32)
				{
					return 'V';
				}
				if (b != 64)
				{
					throw new InvalidOperationException("Unknown operand class (" + this.ptgClass + ")");
				}
				return 'A';
			}
		}

		// Token: 0x06000130 RID: 304
		public abstract void Write(LittleEndianOutput out1);

		// Token: 0x06000131 RID: 305
		public abstract string ToFormulaString();

		// Token: 0x06000132 RID: 306 RVA: 0x00004597 File Offset: 0x00002797
		public override string ToString()
		{
			return base.GetType().ToString();
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000133 RID: 307 RVA: 0x000045A4 File Offset: 0x000027A4
		// (set) Token: 0x06000134 RID: 308 RVA: 0x000045AC File Offset: 0x000027AC
		public byte PtgClass
		{
			get
			{
				return this.ptgClass;
			}
			set
			{
				if (this.IsBaseToken)
				{
					throw new Exception("SetClass should not be called on a base token");
				}
				this.ptgClass = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000135 RID: 309
		public abstract byte DefaultOperandClass { get; }

		// Token: 0x06000136 RID: 310 RVA: 0x000045C8 File Offset: 0x000027C8
		object ICloneable.Clone()
		{
			throw new NotImplementedException();
		}

		// Token: 0x040000B6 RID: 182
		public const byte CLASS_REF = 0;

		// Token: 0x040000B7 RID: 183
		public const byte CLASS_VALUE = 32;

		// Token: 0x040000B8 RID: 184
		public const byte CLASS_ARRAY = 64;

		// Token: 0x040000B9 RID: 185
		public static Ptg[] EMPTY_PTG_ARRAY = new Ptg[0];

		// Token: 0x040000BA RID: 186
		private byte ptgClass;
	}
}
