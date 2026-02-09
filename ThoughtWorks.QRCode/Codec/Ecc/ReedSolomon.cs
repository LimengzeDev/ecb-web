using System;

namespace ThoughtWorks.QRCode.Codec.Ecc
{
	// Token: 0x02000015 RID: 21
	public class ReedSolomon
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00007CA8 File Offset: 0x00006CA8
		public virtual bool CorrectionSucceeded
		{
			get
			{
				return this.correctionSucceeded;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00007CC0 File Offset: 0x00006CC0
		public virtual int NumCorrectedErrors
		{
			get
			{
				return this.NErrors;
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00007CD8 File Offset: 0x00006CD8
		public ReedSolomon(int[] source, int NPAR)
		{
			this.initializeGaloisTables();
			this.y = source;
			this.NPAR = NPAR;
			this.MAXDEG = NPAR * 2;
			this.synBytes = new int[this.MAXDEG];
			this.Lambda = new int[this.MAXDEG];
			this.Omega = new int[this.MAXDEG];
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00007D90 File Offset: 0x00006D90
		internal virtual void initializeGaloisTables()
		{
			int num7;
			int num6;
			int num5;
			int num4;
			int num3;
			int num2;
			int num = num2 = (num3 = (num4 = (num5 = (num6 = (num7 = 0)))));
			int num8 = 1;
			this.gexp[0] = 1;
			this.gexp[255] = this.gexp[0];
			this.glog[0] = 0;
			for (int i = 1; i < 256; i++)
			{
				int num9 = num7;
				num7 = num6;
				num6 = num5;
				num5 = num4;
				num4 = (num3 ^ num9);
				num3 = (num ^ num9);
				num = (num2 ^ num9);
				num2 = num8;
				num8 = num9;
				this.gexp[i] = num8 + num2 * 2 + num * 4 + num3 * 8 + num4 * 16 + num5 * 32 + num6 * 64 + num7 * 128;
				this.gexp[i + 255] = this.gexp[i];
			}
			for (int i = 1; i < 256; i++)
			{
				for (int j = 0; j < 256; j++)
				{
					if (this.gexp[j] == i)
					{
						this.glog[i] = j;
						break;
					}
				}
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00007EB8 File Offset: 0x00006EB8
		internal virtual int gmult(int a, int b)
		{
			int result;
			if (a == 0 || b == 0)
			{
				result = 0;
			}
			else
			{
				int num = this.glog[a];
				int num2 = this.glog[b];
				result = this.gexp[num + num2];
			}
			return result;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00007EFC File Offset: 0x00006EFC
		internal virtual int ginv(int elt)
		{
			return this.gexp[255 - this.glog[elt]];
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00007F24 File Offset: 0x00006F24
		internal virtual void decode_data(int[] data)
		{
			for (int i = 0; i < this.MAXDEG; i++)
			{
				int num = 0;
				for (int j = 0; j < data.Length; j++)
				{
					num = (data[j] ^ this.gmult(this.gexp[i + 1], num));
				}
				this.synBytes[i] = num;
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00007F80 File Offset: 0x00006F80
		public virtual void correct()
		{
			this.decode_data(this.y);
			this.correctionSucceeded = true;
			bool flag = false;
			for (int i = 0; i < this.synBytes.Length; i++)
			{
				if (this.synBytes[i] != 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.correctionSucceeded = this.correct_errors_erasures(this.y, this.y.Length, 0, new int[1]);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00007FF8 File Offset: 0x00006FF8
		internal virtual void Modified_Berlekamp_Massey()
		{
			int[] array = new int[this.MAXDEG];
			int[] array2 = new int[this.MAXDEG];
			int[] array3 = new int[this.MAXDEG];
			int[] array4 = new int[this.MAXDEG];
			this.init_gamma(array4);
			this.copy_poly(array3, array4);
			this.mul_z_poly(array3);
			this.copy_poly(array, array4);
			int num = -1;
			int num2 = this.NErasures;
			for (int i = this.NErasures; i < 8; i++)
			{
				int num3 = this.compute_discrepancy(array, this.synBytes, num2, i);
				if (num3 != 0)
				{
					for (int j = 0; j < this.MAXDEG; j++)
					{
						array2[j] = (array[j] ^ this.gmult(num3, array3[j]));
					}
					if (num2 < i - num)
					{
						int num4 = i - num;
						num = i - num2;
						for (int j = 0; j < this.MAXDEG; j++)
						{
							array3[j] = this.gmult(array[j], this.ginv(num3));
						}
						num2 = num4;
					}
					for (int j = 0; j < this.MAXDEG; j++)
					{
						array[j] = array2[j];
					}
				}
				this.mul_z_poly(array3);
			}
			for (int j = 0; j < this.MAXDEG; j++)
			{
				this.Lambda[j] = array[j];
			}
			this.compute_modified_omega();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000818C File Offset: 0x0000718C
		internal virtual void compute_modified_omega()
		{
			int[] array = new int[this.MAXDEG * 2];
			this.mult_polys(array, this.Lambda, this.synBytes);
			this.zero_poly(this.Omega);
			for (int i = 0; i < this.NPAR; i++)
			{
				this.Omega[i] = array[i];
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000081EC File Offset: 0x000071EC
		internal virtual void mult_polys(int[] dst, int[] p1, int[] p2)
		{
			int[] array = new int[this.MAXDEG * 2];
			for (int i = 0; i < this.MAXDEG * 2; i++)
			{
				dst[i] = 0;
			}
			for (int i = 0; i < this.MAXDEG; i++)
			{
				for (int j = this.MAXDEG; j < this.MAXDEG * 2; j++)
				{
					array[j] = 0;
				}
				for (int j = 0; j < this.MAXDEG; j++)
				{
					array[j] = this.gmult(p2[j], p1[i]);
				}
				for (int j = this.MAXDEG * 2 - 1; j >= i; j--)
				{
					array[j] = array[j - i];
				}
				for (int j = 0; j < i; j++)
				{
					array[j] = 0;
				}
				for (int j = 0; j < this.MAXDEG * 2; j++)
				{
					dst[j] ^= array[j];
				}
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000082EC File Offset: 0x000072EC
		internal virtual void init_gamma(int[] gamma)
		{
			int[] array = new int[this.MAXDEG];
			this.zero_poly(gamma);
			this.zero_poly(array);
			gamma[0] = 1;
			for (int i = 0; i < this.NErasures; i++)
			{
				this.copy_poly(array, gamma);
				this.scale_poly(this.gexp[this.ErasureLocs[i]], array);
				this.mul_z_poly(array);
				this.add_polys(gamma, array);
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00008364 File Offset: 0x00007364
		internal virtual void compute_next_omega(int d, int[] A, int[] dst, int[] src)
		{
			for (int i = 0; i < this.MAXDEG; i++)
			{
				dst[i] = (src[i] ^ this.gmult(d, A[i]));
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000839C File Offset: 0x0000739C
		internal virtual int compute_discrepancy(int[] lambda, int[] S, int L, int n)
		{
			int num = 0;
			for (int i = 0; i <= L; i++)
			{
				num ^= this.gmult(lambda[i], S[n - i]);
			}
			return num;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000083D8 File Offset: 0x000073D8
		internal virtual void add_polys(int[] dst, int[] src)
		{
			for (int i = 0; i < this.MAXDEG; i++)
			{
				dst[i] ^= src[i];
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00008414 File Offset: 0x00007414
		internal virtual void copy_poly(int[] dst, int[] src)
		{
			for (int i = 0; i < this.MAXDEG; i++)
			{
				dst[i] = src[i];
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00008440 File Offset: 0x00007440
		internal virtual void scale_poly(int k, int[] poly)
		{
			for (int i = 0; i < this.MAXDEG; i++)
			{
				poly[i] = this.gmult(k, poly[i]);
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00008470 File Offset: 0x00007470
		internal virtual void zero_poly(int[] poly)
		{
			for (int i = 0; i < this.MAXDEG; i++)
			{
				poly[i] = 0;
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00008498 File Offset: 0x00007498
		internal virtual void mul_z_poly(int[] src)
		{
			for (int i = this.MAXDEG - 1; i > 0; i--)
			{
				src[i] = src[i - 1];
			}
			src[0] = 0;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000084CC File Offset: 0x000074CC
		internal virtual void Find_Roots()
		{
			this.NErrors = 0;
			for (int i = 1; i < 256; i++)
			{
				int num = 0;
				for (int j = 0; j < this.NPAR + 1; j++)
				{
					num ^= this.gmult(this.gexp[j * i % 255], this.Lambda[j]);
				}
				if (num == 0)
				{
					this.ErrorLocs[this.NErrors] = 255 - i;
					this.NErrors++;
				}
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00008564 File Offset: 0x00007564
		internal virtual bool correct_errors_erasures(int[] codeword, int csize, int nerasures, int[] erasures)
		{
			this.NErasures = nerasures;
			for (int i = 0; i < this.NErasures; i++)
			{
				this.ErasureLocs[i] = erasures[i];
			}
			this.Modified_Berlekamp_Massey();
			this.Find_Roots();
			bool result;
			if (this.NErrors <= this.NPAR || this.NErrors > 0)
			{
				for (int j = 0; j < this.NErrors; j++)
				{
					if (this.ErrorLocs[j] >= csize)
					{
						return false;
					}
				}
				for (int j = 0; j < this.NErrors; j++)
				{
					int i = this.ErrorLocs[j];
					int num = 0;
					for (int k = 0; k < this.MAXDEG; k++)
					{
						num ^= this.gmult(this.Omega[k], this.gexp[(255 - i) * k % 255]);
					}
					int num2 = 0;
					for (int k = 1; k < this.MAXDEG; k += 2)
					{
						num2 ^= this.gmult(this.Lambda[k], this.gexp[(255 - i) * (k - 1) % 255]);
					}
					int num3 = this.gmult(num, this.ginv(num2));
					codeword[csize - i - 1] ^= num3;
				}
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0400003E RID: 62
		internal int[] y;

		// Token: 0x0400003F RID: 63
		internal int[] gexp = new int[512];

		// Token: 0x04000040 RID: 64
		internal int[] glog = new int[256];

		// Token: 0x04000041 RID: 65
		internal int NPAR;

		// Token: 0x04000042 RID: 66
		internal int MAXDEG;

		// Token: 0x04000043 RID: 67
		internal int[] synBytes;

		// Token: 0x04000044 RID: 68
		internal int[] Lambda;

		// Token: 0x04000045 RID: 69
		internal int[] Omega;

		// Token: 0x04000046 RID: 70
		internal int[] ErrorLocs = new int[256];

		// Token: 0x04000047 RID: 71
		internal int NErrors;

		// Token: 0x04000048 RID: 72
		internal int[] ErasureLocs = new int[256];

		// Token: 0x04000049 RID: 73
		internal int NErasures = 0;

		// Token: 0x0400004A RID: 74
		internal bool correctionSucceeded = true;
	}
}
