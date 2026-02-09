using System;

namespace zlib
{
	// Token: 0x0200003C RID: 60
	internal sealed class Deflate
	{
		// Token: 0x06000348 RID: 840 RVA: 0x00013934 File Offset: 0x00012934
		internal Deflate()
		{
			this.dyn_ltree = new short[Deflate.HEAP_SIZE * 2];
			this.dyn_dtree = new short[122];
			this.bl_tree = new short[78];
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000139CC File Offset: 0x000129CC
		internal void lm_init()
		{
			this.window_size = 2 * this.w_size;
			this.head[this.hash_size - 1] = 0;
			for (int i = 0; i < this.hash_size - 1; i++)
			{
				this.head[i] = 0;
			}
			this.max_lazy_match = Deflate.config_table[this.level].max_lazy;
			this.good_match = Deflate.config_table[this.level].good_length;
			this.nice_match = Deflate.config_table[this.level].nice_length;
			this.max_chain_length = Deflate.config_table[this.level].max_chain;
			this.strstart = 0;
			this.block_start = 0;
			this.lookahead = 0;
			this.match_length = (this.prev_length = 2);
			this.match_available = 0;
			this.ins_h = 0;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00013AA4 File Offset: 0x00012AA4
		internal void tr_init()
		{
			this.l_desc.dyn_tree = this.dyn_ltree;
			this.l_desc.stat_desc = StaticTree.static_l_desc;
			this.d_desc.dyn_tree = this.dyn_dtree;
			this.d_desc.stat_desc = StaticTree.static_d_desc;
			this.bl_desc.dyn_tree = this.bl_tree;
			this.bl_desc.stat_desc = StaticTree.static_bl_desc;
			this.bi_buf = 0;
			this.bi_valid = 0;
			this.last_eob_len = 8;
			this.init_block();
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00013B30 File Offset: 0x00012B30
		internal void init_block()
		{
			for (int i = 0; i < Deflate.L_CODES; i++)
			{
				this.dyn_ltree[i * 2] = 0;
			}
			for (int j = 0; j < 30; j++)
			{
				this.dyn_dtree[j * 2] = 0;
			}
			for (int k = 0; k < 19; k++)
			{
				this.bl_tree[k * 2] = 0;
			}
			this.dyn_ltree[512] = 1;
			this.opt_len = (this.static_len = 0);
			this.last_lit = (this.matches = 0);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00013BB8 File Offset: 0x00012BB8
		internal void pqdownheap(short[] tree, int k)
		{
			int num = this.heap[k];
			for (int i = k << 1; i <= this.heap_len; i <<= 1)
			{
				if (i < this.heap_len && Deflate.smaller(tree, this.heap[i + 1], this.heap[i], this.depth))
				{
					i++;
				}
				if (Deflate.smaller(tree, num, this.heap[i], this.depth))
				{
					break;
				}
				this.heap[k] = this.heap[i];
				k = i;
			}
			this.heap[k] = num;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00013C41 File Offset: 0x00012C41
		internal static bool smaller(short[] tree, int n, int m, byte[] depth)
		{
			return tree[n * 2] < tree[m * 2] || (tree[n * 2] == tree[m * 2] && depth[n] <= depth[m]);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00013C6C File Offset: 0x00012C6C
		internal void scan_tree(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			tree[(max_code + 1) * 2 + 1] = (short)SupportClass.Identity(65535L);
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						this.bl_tree[num6 * 2] = (short)((int)this.bl_tree[num6 * 2] + num3);
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							short[] array = this.bl_tree;
							int num7 = num6 * 2;
							array[num7] += 1;
						}
						short[] array2 = this.bl_tree;
						int num8 = 32;
						array2[num8] += 1;
					}
					else if (num3 <= 10)
					{
						short[] array3 = this.bl_tree;
						int num9 = 34;
						array3[num9] += 1;
					}
					else
					{
						short[] array4 = this.bl_tree;
						int num10 = 36;
						array4[num10] += 1;
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00013DA0 File Offset: 0x00012DA0
		internal int build_bl_tree()
		{
			this.scan_tree(this.dyn_ltree, this.l_desc.max_code);
			this.scan_tree(this.dyn_dtree, this.d_desc.max_code);
			this.bl_desc.build_tree(this);
			int num = 18;
			while (num >= 3 && this.bl_tree[(int)(Tree.bl_order[num] * 2 + 1)] == 0)
			{
				num--;
			}
			this.opt_len += 3 * (num + 1) + 5 + 5 + 4;
			return num;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00013E24 File Offset: 0x00012E24
		internal void send_all_trees(int lcodes, int dcodes, int blcodes)
		{
			this.send_bits(lcodes - 257, 5);
			this.send_bits(dcodes - 1, 5);
			this.send_bits(blcodes - 4, 4);
			for (int i = 0; i < blcodes; i++)
			{
				this.send_bits((int)this.bl_tree[(int)(Tree.bl_order[i] * 2 + 1)], 3);
			}
			this.send_tree(this.dyn_ltree, lcodes - 1);
			this.send_tree(this.dyn_dtree, dcodes - 1);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00013E98 File Offset: 0x00012E98
		internal void send_tree(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						do
						{
							this.send_code(num6, this.bl_tree);
						}
						while (--num3 != 0);
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							this.send_code(num6, this.bl_tree);
							num3--;
						}
						this.send_code(16, this.bl_tree);
						this.send_bits(num3 - 3, 2);
					}
					else if (num3 <= 10)
					{
						this.send_code(17, this.bl_tree);
						this.send_bits(num3 - 3, 3);
					}
					else
					{
						this.send_code(18, this.bl_tree);
						this.send_bits(num3 - 11, 7);
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00013FA5 File Offset: 0x00012FA5
		internal void put_byte(byte[] p, int start, int len)
		{
			Array.Copy(p, start, this.pending_buf, this.pending, len);
			this.pending += len;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00013FCC File Offset: 0x00012FCC
		internal void put_byte(byte c)
		{
			this.pending_buf[this.pending++] = c;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00013FF2 File Offset: 0x00012FF2
		internal void put_short(int w)
		{
			this.put_byte((byte)w);
			this.put_byte((byte)SupportClass.URShift(w, 8));
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0001400A File Offset: 0x0001300A
		internal void putShortMSB(int b)
		{
			this.put_byte((byte)(b >> 8));
			this.put_byte((byte)b);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0001401E File Offset: 0x0001301E
		internal void send_code(int c, short[] tree)
		{
			this.send_bits((int)tree[c * 2] & 65535, (int)tree[c * 2 + 1] & 65535);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00014040 File Offset: 0x00013040
		internal void send_bits(int value_Renamed, int length)
		{
			if (this.bi_valid > 16 - length)
			{
				this.bi_buf = (short)((ushort)this.bi_buf | (ushort)(value_Renamed << this.bi_valid & 65535));
				this.put_short((int)this.bi_buf);
				this.bi_buf = (short)SupportClass.URShift(value_Renamed, 16 - this.bi_valid);
				this.bi_valid += length - 16;
				return;
			}
			this.bi_buf = (short)((ushort)this.bi_buf | (ushort)(value_Renamed << this.bi_valid & 65535));
			this.bi_valid += length;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000140E4 File Offset: 0x000130E4
		internal void _tr_align()
		{
			this.send_bits(2, 3);
			this.send_code(256, StaticTree.static_ltree);
			this.bi_flush();
			if (1 + this.last_eob_len + 10 - this.bi_valid < 9)
			{
				this.send_bits(2, 3);
				this.send_code(256, StaticTree.static_ltree);
				this.bi_flush();
			}
			this.last_eob_len = 7;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0001414C File Offset: 0x0001314C
		internal bool _tr_tally(int dist, int lc)
		{
			this.pending_buf[this.d_buf + this.last_lit * 2] = (byte)SupportClass.URShift(dist, 8);
			this.pending_buf[this.d_buf + this.last_lit * 2 + 1] = (byte)dist;
			this.pending_buf[this.l_buf + this.last_lit] = (byte)lc;
			this.last_lit++;
			if (dist == 0)
			{
				short[] array = this.dyn_ltree;
				int num = lc * 2;
				array[num] += 1;
			}
			else
			{
				this.matches++;
				dist--;
				short[] array2 = this.dyn_ltree;
				int num2 = ((int)Tree._length_code[lc] + 256 + 1) * 2;
				array2[num2] += 1;
				short[] array3 = this.dyn_dtree;
				int num3 = Tree.d_code(dist) * 2;
				array3[num3] += 1;
			}
			if ((this.last_lit & 8191) == 0 && this.level > 2)
			{
				int num4 = this.last_lit * 8;
				int num5 = this.strstart - this.block_start;
				for (int i = 0; i < 30; i++)
				{
					num4 = (int)((long)num4 + (long)this.dyn_dtree[i * 2] * (5L + (long)Tree.extra_dbits[i]));
				}
				num4 = SupportClass.URShift(num4, 3);
				if (this.matches < this.last_lit / 2 && num4 < num5 / 2)
				{
					return true;
				}
			}
			return this.last_lit == this.lit_bufsize - 1;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000142BC File Offset: 0x000132BC
		internal void compress_block(short[] ltree, short[] dtree)
		{
			int num = 0;
			if (this.last_lit != 0)
			{
				do
				{
					int num2 = ((int)this.pending_buf[this.d_buf + num * 2] << 8 & 65280) | (int)(this.pending_buf[this.d_buf + num * 2 + 1] & byte.MaxValue);
					int num3 = (int)(this.pending_buf[this.l_buf + num] & byte.MaxValue);
					num++;
					if (num2 == 0)
					{
						this.send_code(num3, ltree);
					}
					else
					{
						int num4 = (int)Tree._length_code[num3];
						this.send_code(num4 + 256 + 1, ltree);
						int num5 = Tree.extra_lbits[num4];
						if (num5 != 0)
						{
							num3 -= Tree.base_length[num4];
							this.send_bits(num3, num5);
						}
						num2--;
						num4 = Tree.d_code(num2);
						this.send_code(num4, dtree);
						num5 = Tree.extra_dbits[num4];
						if (num5 != 0)
						{
							num2 -= Tree.base_dist[num4];
							this.send_bits(num2, num5);
						}
					}
				}
				while (num < this.last_lit);
			}
			this.send_code(256, ltree);
			this.last_eob_len = (int)ltree[513];
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000143C4 File Offset: 0x000133C4
		internal void set_data_type()
		{
			int i = 0;
			int num = 0;
			int num2 = 0;
			while (i < 7)
			{
				num2 += (int)this.dyn_ltree[i * 2];
				i++;
			}
			while (i < 128)
			{
				num += (int)this.dyn_ltree[i * 2];
				i++;
			}
			while (i < 256)
			{
				num2 += (int)this.dyn_ltree[i * 2];
				i++;
			}
			this.data_type = ((num2 > SupportClass.URShift(num, 2)) ? 0 : 1);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0001443C File Offset: 0x0001343C
		internal void bi_flush()
		{
			if (this.bi_valid == 16)
			{
				this.put_short((int)this.bi_buf);
				this.bi_buf = 0;
				this.bi_valid = 0;
				return;
			}
			if (this.bi_valid >= 8)
			{
				this.put_byte((byte)this.bi_buf);
				this.bi_buf = (short)SupportClass.URShift((int)this.bi_buf, 8);
				this.bi_valid -= 8;
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000144A5 File Offset: 0x000134A5
		internal void bi_windup()
		{
			if (this.bi_valid > 8)
			{
				this.put_short((int)this.bi_buf);
			}
			else if (this.bi_valid > 0)
			{
				this.put_byte((byte)this.bi_buf);
			}
			this.bi_buf = 0;
			this.bi_valid = 0;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000144E2 File Offset: 0x000134E2
		internal void copy_block(int buf, int len, bool header)
		{
			this.bi_windup();
			this.last_eob_len = 8;
			if (header)
			{
				this.put_short((int)((short)len));
				this.put_short((int)((short)(~(short)len)));
			}
			this.put_byte(this.window, buf, len);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00014513 File Offset: 0x00013513
		internal void flush_block_only(bool eof)
		{
			this._tr_flush_block((this.block_start >= 0) ? this.block_start : -1, this.strstart - this.block_start, eof);
			this.block_start = this.strstart;
			this.strm.flush_pending();
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00014554 File Offset: 0x00013554
		internal int deflate_stored(int flush)
		{
			int num = 65535;
			if (num > this.pending_buf_size - 5)
			{
				num = this.pending_buf_size - 5;
			}
			for (;;)
			{
				if (this.lookahead <= 1)
				{
					this.fill_window();
					if (this.lookahead == 0 && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto IL_D7;
					}
				}
				this.strstart += this.lookahead;
				this.lookahead = 0;
				int num2 = this.block_start + num;
				if (this.strstart == 0 || this.strstart >= num2)
				{
					this.lookahead = this.strstart - num2;
					this.strstart = num2;
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
				if (this.strstart - this.block_start >= this.w_size - Deflate.MIN_LOOKAHEAD)
				{
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_D7:
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				if (flush != 4)
				{
					return 0;
				}
				return 2;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0001465E File Offset: 0x0001365E
		internal void _tr_stored_block(int buf, int stored_len, bool eof)
		{
			this.send_bits(eof ? 1 : 0, 3);
			this.copy_block(buf, stored_len, true);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00014678 File Offset: 0x00013678
		internal void _tr_flush_block(int buf, int stored_len, bool eof)
		{
			int num = 0;
			int num2;
			int num3;
			if (this.level > 0)
			{
				if (this.data_type == 2)
				{
					this.set_data_type();
				}
				this.l_desc.build_tree(this);
				this.d_desc.build_tree(this);
				num = this.build_bl_tree();
				num2 = SupportClass.URShift(this.opt_len + 3 + 7, 3);
				num3 = SupportClass.URShift(this.static_len + 3 + 7, 3);
				if (num3 <= num2)
				{
					num2 = num3;
				}
			}
			else
			{
				num3 = (num2 = stored_len + 5);
			}
			if (stored_len + 4 <= num2 && buf != -1)
			{
				this._tr_stored_block(buf, stored_len, eof);
			}
			else if (num3 == num2)
			{
				this.send_bits(2 + (eof ? 1 : 0), 3);
				this.compress_block(StaticTree.static_ltree, StaticTree.static_dtree);
			}
			else
			{
				this.send_bits(4 + (eof ? 1 : 0), 3);
				this.send_all_trees(this.l_desc.max_code + 1, this.d_desc.max_code + 1, num + 1);
				this.compress_block(this.dyn_ltree, this.dyn_dtree);
			}
			this.init_block();
			if (eof)
			{
				this.bi_windup();
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00014780 File Offset: 0x00013780
		internal void fill_window()
		{
			for (;;)
			{
				int num = this.window_size - this.lookahead - this.strstart;
				int num2;
				if (num == 0 && this.strstart == 0 && this.lookahead == 0)
				{
					num = this.w_size;
				}
				else if (num == -1)
				{
					num--;
				}
				else if (this.strstart >= this.w_size + this.w_size - Deflate.MIN_LOOKAHEAD)
				{
					Array.Copy(this.window, this.w_size, this.window, 0, this.w_size);
					this.match_start -= this.w_size;
					this.strstart -= this.w_size;
					this.block_start -= this.w_size;
					num2 = this.hash_size;
					int num3 = num2;
					do
					{
						int num4 = (int)this.head[--num3] & 65535;
						this.head[num3] = (short)((num4 >= this.w_size) ? (num4 - this.w_size) : 0);
					}
					while (--num2 != 0);
					num2 = this.w_size;
					num3 = num2;
					do
					{
						int num4 = (int)this.prev[--num3] & 65535;
						this.prev[num3] = (short)((num4 >= this.w_size) ? (num4 - this.w_size) : 0);
					}
					while (--num2 != 0);
					num += this.w_size;
				}
				if (this.strm.avail_in == 0)
				{
					break;
				}
				num2 = this.strm.read_buf(this.window, this.strstart + this.lookahead, num);
				this.lookahead += num2;
				if (this.lookahead >= 3)
				{
					this.ins_h = (int)(this.window[this.strstart] & byte.MaxValue);
					this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 1] & byte.MaxValue)) & this.hash_mask);
				}
				if (this.lookahead >= Deflate.MIN_LOOKAHEAD || this.strm.avail_in == 0)
				{
					return;
				}
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0001497C File Offset: 0x0001397C
		internal int deflate_fast(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.lookahead < Deflate.MIN_LOOKAHEAD)
				{
					this.fill_window();
					if (this.lookahead < Deflate.MIN_LOOKAHEAD && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto IL_2C6;
					}
				}
				if (this.lookahead >= 3)
				{
					this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
					num = ((int)this.head[this.ins_h] & 65535);
					this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
					this.head[this.ins_h] = (short)this.strstart;
				}
				if ((long)num != 0L && (this.strstart - num & 65535) <= this.w_size - Deflate.MIN_LOOKAHEAD && this.strategy != 2)
				{
					this.match_length = this.longest_match(num);
				}
				bool flag;
				if (this.match_length >= 3)
				{
					flag = this._tr_tally(this.strstart - this.match_start, this.match_length - 3);
					this.lookahead -= this.match_length;
					if (this.match_length <= this.max_lazy_match && this.lookahead >= 3)
					{
						this.match_length--;
						do
						{
							this.strstart++;
							this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
							num = ((int)this.head[this.ins_h] & 65535);
							this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
							this.head[this.ins_h] = (short)this.strstart;
						}
						while (--this.match_length != 0);
						this.strstart++;
					}
					else
					{
						this.strstart += this.match_length;
						this.match_length = 0;
						this.ins_h = (int)(this.window[this.strstart] & byte.MaxValue);
						this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 1] & byte.MaxValue)) & this.hash_mask);
					}
				}
				else
				{
					flag = this._tr_tally(0, (int)(this.window[this.strstart] & byte.MaxValue));
					this.lookahead--;
					this.strstart++;
				}
				if (flag)
				{
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_2C6:
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				if (flush == 4)
				{
					return 2;
				}
				return 0;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00014C78 File Offset: 0x00013C78
		internal int deflate_slow(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.lookahead < Deflate.MIN_LOOKAHEAD)
				{
					this.fill_window();
					if (this.lookahead < Deflate.MIN_LOOKAHEAD && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto IL_325;
					}
				}
				if (this.lookahead >= 3)
				{
					this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
					num = ((int)this.head[this.ins_h] & 65535);
					this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
					this.head[this.ins_h] = (short)this.strstart;
				}
				this.prev_length = this.match_length;
				this.prev_match = this.match_start;
				this.match_length = 2;
				if (num != 0 && this.prev_length < this.max_lazy_match && (this.strstart - num & 65535) <= this.w_size - Deflate.MIN_LOOKAHEAD)
				{
					if (this.strategy != 2)
					{
						this.match_length = this.longest_match(num);
					}
					if (this.match_length <= 5 && (this.strategy == 1 || (this.match_length == 3 && this.strstart - this.match_start > 4096)))
					{
						this.match_length = 2;
					}
				}
				if (this.prev_length >= 3 && this.match_length <= this.prev_length)
				{
					int num2 = this.strstart + this.lookahead - 3;
					bool flag = this._tr_tally(this.strstart - 1 - this.prev_match, this.prev_length - 3);
					this.lookahead -= this.prev_length - 1;
					this.prev_length -= 2;
					do
					{
						if (++this.strstart <= num2)
						{
							this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
							num = ((int)this.head[this.ins_h] & 65535);
							this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
							this.head[this.ins_h] = (short)this.strstart;
						}
					}
					while (--this.prev_length != 0);
					this.match_available = 0;
					this.match_length = 2;
					this.strstart++;
					if (flag)
					{
						this.flush_block_only(false);
						if (this.strm.avail_out == 0)
						{
							return 0;
						}
					}
				}
				else if (this.match_available != 0)
				{
					bool flag = this._tr_tally(0, (int)(this.window[this.strstart - 1] & byte.MaxValue));
					if (flag)
					{
						this.flush_block_only(false);
					}
					this.strstart++;
					this.lookahead--;
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
				else
				{
					this.match_available = 1;
					this.strstart++;
					this.lookahead--;
				}
			}
			return 0;
			IL_325:
			if (this.match_available != 0)
			{
				bool flag = this._tr_tally(0, (int)(this.window[this.strstart - 1] & byte.MaxValue));
				this.match_available = 0;
			}
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				if (flush == 4)
				{
					return 2;
				}
				return 0;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00014FFC File Offset: 0x00013FFC
		internal int longest_match(int cur_match)
		{
			int num = this.max_chain_length;
			int num2 = this.strstart;
			int num3 = this.prev_length;
			int num4 = (this.strstart > this.w_size - Deflate.MIN_LOOKAHEAD) ? (this.strstart - (this.w_size - Deflate.MIN_LOOKAHEAD)) : 0;
			int num5 = this.nice_match;
			int num6 = this.w_mask;
			int num7 = this.strstart + 258;
			byte b = this.window[num2 + num3 - 1];
			byte b2 = this.window[num2 + num3];
			if (this.prev_length >= this.good_match)
			{
				num >>= 2;
			}
			if (num5 > this.lookahead)
			{
				num5 = this.lookahead;
			}
			do
			{
				int num8 = cur_match;
				if (this.window[num8 + num3] == b2 && this.window[num8 + num3 - 1] == b && this.window[num8] == this.window[num2] && this.window[++num8] == this.window[num2 + 1])
				{
					num2 += 2;
					num8++;
					while (this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && num2 < num7)
					{
					}
					int num9 = 258 - (num7 - num2);
					num2 = num7 - 258;
					if (num9 > num3)
					{
						this.match_start = cur_match;
						num3 = num9;
						if (num9 >= num5)
						{
							break;
						}
						b = this.window[num2 + num3 - 1];
						b2 = this.window[num2 + num3];
					}
				}
			}
			while ((cur_match = ((int)this.prev[cur_match & num6] & 65535)) > num4 && --num != 0);
			if (num3 <= this.lookahead)
			{
				return num3;
			}
			return this.lookahead;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00015263 File Offset: 0x00014263
		internal int deflateInit(ZStream strm, int level, int bits)
		{
			return this.deflateInit2(strm, level, 8, bits, 8, 0);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00015271 File Offset: 0x00014271
		internal int deflateInit(ZStream strm, int level)
		{
			return this.deflateInit(strm, level, 15);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00015280 File Offset: 0x00014280
		internal int deflateInit2(ZStream strm, int level, int method, int windowBits, int memLevel, int strategy)
		{
			int num = 0;
			strm.msg = null;
			if (level == -1)
			{
				level = 6;
			}
			if (windowBits < 0)
			{
				num = 1;
				windowBits = -windowBits;
			}
			if (memLevel < 1 || memLevel > 9 || method != 8 || windowBits < 9 || windowBits > 15 || level < 0 || level > 9 || strategy < 0 || strategy > 2)
			{
				return -2;
			}
			strm.dstate = this;
			this.noheader = num;
			this.w_bits = windowBits;
			this.w_size = 1 << this.w_bits;
			this.w_mask = this.w_size - 1;
			this.hash_bits = memLevel + 7;
			this.hash_size = 1 << this.hash_bits;
			this.hash_mask = this.hash_size - 1;
			this.hash_shift = (this.hash_bits + 3 - 1) / 3;
			this.window = new byte[this.w_size * 2];
			this.prev = new short[this.w_size];
			this.head = new short[this.hash_size];
			this.lit_bufsize = 1 << memLevel + 6;
			this.pending_buf = new byte[this.lit_bufsize * 4];
			this.pending_buf_size = this.lit_bufsize * 4;
			this.d_buf = this.lit_bufsize / 2;
			this.l_buf = 3 * this.lit_bufsize;
			this.level = level;
			this.strategy = strategy;
			this.method = (byte)method;
			return this.deflateReset(strm);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000153EC File Offset: 0x000143EC
		internal int deflateReset(ZStream strm)
		{
			strm.total_in = (strm.total_out = 0L);
			strm.msg = null;
			strm.data_type = 2;
			this.pending = 0;
			this.pending_out = 0;
			if (this.noheader < 0)
			{
				this.noheader = 0;
			}
			this.status = ((this.noheader != 0) ? 113 : 42);
			strm.adler = strm._adler.adler32(0L, null, 0, 0);
			this.last_flush = 0;
			this.tr_init();
			this.lm_init();
			return 0;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00015474 File Offset: 0x00014474
		internal int deflateEnd()
		{
			if (this.status != 42 && this.status != 113 && this.status != 666)
			{
				return -2;
			}
			this.pending_buf = null;
			this.head = null;
			this.prev = null;
			this.window = null;
			if (this.status != 113)
			{
				return 0;
			}
			return -3;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x000154D0 File Offset: 0x000144D0
		internal int deflateParams(ZStream strm, int _level, int _strategy)
		{
			int result = 0;
			if (_level == -1)
			{
				_level = 6;
			}
			if (_level < 0 || _level > 9 || _strategy < 0 || _strategy > 2)
			{
				return -2;
			}
			if (Deflate.config_table[this.level].func != Deflate.config_table[_level].func && strm.total_in != 0L)
			{
				result = strm.deflate(1);
			}
			if (this.level != _level)
			{
				this.level = _level;
				this.max_lazy_match = Deflate.config_table[this.level].max_lazy;
				this.good_match = Deflate.config_table[this.level].good_length;
				this.nice_match = Deflate.config_table[this.level].nice_length;
				this.max_chain_length = Deflate.config_table[this.level].max_chain;
			}
			this.strategy = _strategy;
			return result;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000155A0 File Offset: 0x000145A0
		internal int deflateSetDictionary(ZStream strm, byte[] dictionary, int dictLength)
		{
			int num = dictLength;
			int sourceIndex = 0;
			if (dictionary == null || this.status != 42)
			{
				return -2;
			}
			strm.adler = strm._adler.adler32(strm.adler, dictionary, 0, dictLength);
			if (num < 3)
			{
				return 0;
			}
			if (num > this.w_size - Deflate.MIN_LOOKAHEAD)
			{
				num = this.w_size - Deflate.MIN_LOOKAHEAD;
				sourceIndex = dictLength - num;
			}
			Array.Copy(dictionary, sourceIndex, this.window, 0, num);
			this.strstart = num;
			this.block_start = num;
			this.ins_h = (int)(this.window[0] & byte.MaxValue);
			this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[1] & byte.MaxValue)) & this.hash_mask);
			for (int i = 0; i <= num - 3; i++)
			{
				this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[i + 2] & byte.MaxValue)) & this.hash_mask);
				this.prev[i & this.w_mask] = this.head[this.ins_h];
				this.head[this.ins_h] = (short)i;
			}
			return 0;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000156C8 File Offset: 0x000146C8
		internal int deflate(ZStream strm, int flush)
		{
			if (flush > 4 || flush < 0)
			{
				return -2;
			}
			if (strm.next_out == null || (strm.next_in == null && strm.avail_in != 0) || (this.status == 666 && flush != 4))
			{
				strm.msg = Deflate.z_errmsg[4];
				return -2;
			}
			if (strm.avail_out == 0)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			this.strm = strm;
			int num = this.last_flush;
			this.last_flush = flush;
			if (this.status == 42)
			{
				int num2 = 8 + (this.w_bits - 8 << 4) << 8;
				int num3 = (this.level - 1 & 255) >> 1;
				if (num3 > 3)
				{
					num3 = 3;
				}
				num2 |= num3 << 6;
				if (this.strstart != 0)
				{
					num2 |= 32;
				}
				num2 += 31 - num2 % 31;
				this.status = 113;
				this.putShortMSB(num2);
				if (this.strstart != 0)
				{
					this.putShortMSB((int)SupportClass.URShift(strm.adler, 16));
					this.putShortMSB((int)(strm.adler & 65535L));
				}
				strm.adler = strm._adler.adler32(0L, null, 0, 0);
			}
			if (this.pending != 0)
			{
				strm.flush_pending();
				if (strm.avail_out == 0)
				{
					this.last_flush = -1;
					return 0;
				}
			}
			else if (strm.avail_in == 0 && flush <= num && flush != 4)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			if (this.status == 666 && strm.avail_in != 0)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			if (strm.avail_in != 0 || this.lookahead != 0 || (flush != 0 && this.status != 666))
			{
				int num4 = -1;
				switch (Deflate.config_table[this.level].func)
				{
				case 0:
					num4 = this.deflate_stored(flush);
					break;
				case 1:
					num4 = this.deflate_fast(flush);
					break;
				case 2:
					num4 = this.deflate_slow(flush);
					break;
				}
				if (num4 == 2 || num4 == 3)
				{
					this.status = 666;
				}
				if (num4 == 0 || num4 == 2)
				{
					if (strm.avail_out == 0)
					{
						this.last_flush = -1;
					}
					return 0;
				}
				if (num4 == 1)
				{
					if (flush == 1)
					{
						this._tr_align();
					}
					else
					{
						this._tr_stored_block(0, 0, false);
						if (flush == 3)
						{
							for (int i = 0; i < this.hash_size; i++)
							{
								this.head[i] = 0;
							}
						}
					}
					strm.flush_pending();
					if (strm.avail_out == 0)
					{
						this.last_flush = -1;
						return 0;
					}
				}
			}
			if (flush != 4)
			{
				return 0;
			}
			if (this.noheader != 0)
			{
				return 1;
			}
			this.putShortMSB((int)SupportClass.URShift(strm.adler, 16));
			this.putShortMSB((int)(strm.adler & 65535L));
			strm.flush_pending();
			this.noheader = -1;
			if (this.pending == 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0001598C File Offset: 0x0001498C
		static Deflate()
		{
			Deflate.config_table = new Deflate.Config[10];
			Deflate.config_table[0] = new Deflate.Config(0, 0, 0, 0, 0);
			Deflate.config_table[1] = new Deflate.Config(4, 4, 8, 4, 1);
			Deflate.config_table[2] = new Deflate.Config(4, 5, 16, 8, 1);
			Deflate.config_table[3] = new Deflate.Config(4, 6, 32, 32, 1);
			Deflate.config_table[4] = new Deflate.Config(4, 4, 16, 16, 2);
			Deflate.config_table[5] = new Deflate.Config(8, 16, 32, 32, 2);
			Deflate.config_table[6] = new Deflate.Config(8, 16, 128, 128, 2);
			Deflate.config_table[7] = new Deflate.Config(8, 32, 128, 256, 2);
			Deflate.config_table[8] = new Deflate.Config(32, 128, 258, 1024, 2);
			Deflate.config_table[9] = new Deflate.Config(32, 258, 258, 4096, 2);
		}

		// Token: 0x0400022A RID: 554
		private const int MAX_MEM_LEVEL = 9;

		// Token: 0x0400022B RID: 555
		private const int Z_DEFAULT_COMPRESSION = -1;

		// Token: 0x0400022C RID: 556
		private const int MAX_WBITS = 15;

		// Token: 0x0400022D RID: 557
		private const int DEF_MEM_LEVEL = 8;

		// Token: 0x0400022E RID: 558
		private const int STORED = 0;

		// Token: 0x0400022F RID: 559
		private const int FAST = 1;

		// Token: 0x04000230 RID: 560
		private const int SLOW = 2;

		// Token: 0x04000231 RID: 561
		private const int NeedMore = 0;

		// Token: 0x04000232 RID: 562
		private const int BlockDone = 1;

		// Token: 0x04000233 RID: 563
		private const int FinishStarted = 2;

		// Token: 0x04000234 RID: 564
		private const int FinishDone = 3;

		// Token: 0x04000235 RID: 565
		private const int PRESET_DICT = 32;

		// Token: 0x04000236 RID: 566
		private const int Z_FILTERED = 1;

		// Token: 0x04000237 RID: 567
		private const int Z_HUFFMAN_ONLY = 2;

		// Token: 0x04000238 RID: 568
		private const int Z_DEFAULT_STRATEGY = 0;

		// Token: 0x04000239 RID: 569
		private const int Z_NO_FLUSH = 0;

		// Token: 0x0400023A RID: 570
		private const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x0400023B RID: 571
		private const int Z_SYNC_FLUSH = 2;

		// Token: 0x0400023C RID: 572
		private const int Z_FULL_FLUSH = 3;

		// Token: 0x0400023D RID: 573
		private const int Z_FINISH = 4;

		// Token: 0x0400023E RID: 574
		private const int Z_OK = 0;

		// Token: 0x0400023F RID: 575
		private const int Z_STREAM_END = 1;

		// Token: 0x04000240 RID: 576
		private const int Z_NEED_DICT = 2;

		// Token: 0x04000241 RID: 577
		private const int Z_ERRNO = -1;

		// Token: 0x04000242 RID: 578
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x04000243 RID: 579
		private const int Z_DATA_ERROR = -3;

		// Token: 0x04000244 RID: 580
		private const int Z_MEM_ERROR = -4;

		// Token: 0x04000245 RID: 581
		private const int Z_BUF_ERROR = -5;

		// Token: 0x04000246 RID: 582
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x04000247 RID: 583
		private const int INIT_STATE = 42;

		// Token: 0x04000248 RID: 584
		private const int BUSY_STATE = 113;

		// Token: 0x04000249 RID: 585
		private const int FINISH_STATE = 666;

		// Token: 0x0400024A RID: 586
		private const int Z_DEFLATED = 8;

		// Token: 0x0400024B RID: 587
		private const int STORED_BLOCK = 0;

		// Token: 0x0400024C RID: 588
		private const int STATIC_TREES = 1;

		// Token: 0x0400024D RID: 589
		private const int DYN_TREES = 2;

		// Token: 0x0400024E RID: 590
		private const int Z_BINARY = 0;

		// Token: 0x0400024F RID: 591
		private const int Z_ASCII = 1;

		// Token: 0x04000250 RID: 592
		private const int Z_UNKNOWN = 2;

		// Token: 0x04000251 RID: 593
		private const int Buf_size = 16;

		// Token: 0x04000252 RID: 594
		private const int REP_3_6 = 16;

		// Token: 0x04000253 RID: 595
		private const int REPZ_3_10 = 17;

		// Token: 0x04000254 RID: 596
		private const int REPZ_11_138 = 18;

		// Token: 0x04000255 RID: 597
		private const int MIN_MATCH = 3;

		// Token: 0x04000256 RID: 598
		private const int MAX_MATCH = 258;

		// Token: 0x04000257 RID: 599
		private const int MAX_BITS = 15;

		// Token: 0x04000258 RID: 600
		private const int D_CODES = 30;

		// Token: 0x04000259 RID: 601
		private const int BL_CODES = 19;

		// Token: 0x0400025A RID: 602
		private const int LENGTH_CODES = 29;

		// Token: 0x0400025B RID: 603
		private const int LITERALS = 256;

		// Token: 0x0400025C RID: 604
		private const int END_BLOCK = 256;

		// Token: 0x0400025D RID: 605
		private static Deflate.Config[] config_table;

		// Token: 0x0400025E RID: 606
		private static readonly string[] z_errmsg = new string[]
		{
			"need dictionary",
			"stream end",
			"",
			"file error",
			"stream error",
			"data error",
			"insufficient memory",
			"buffer error",
			"incompatible version",
			""
		};

		// Token: 0x0400025F RID: 607
		private static readonly int MIN_LOOKAHEAD = 262;

		// Token: 0x04000260 RID: 608
		private static readonly int L_CODES = 286;

		// Token: 0x04000261 RID: 609
		private static readonly int HEAP_SIZE = 2 * Deflate.L_CODES + 1;

		// Token: 0x04000262 RID: 610
		internal ZStream strm;

		// Token: 0x04000263 RID: 611
		internal int status;

		// Token: 0x04000264 RID: 612
		internal byte[] pending_buf;

		// Token: 0x04000265 RID: 613
		internal int pending_buf_size;

		// Token: 0x04000266 RID: 614
		internal int pending_out;

		// Token: 0x04000267 RID: 615
		internal int pending;

		// Token: 0x04000268 RID: 616
		internal int noheader;

		// Token: 0x04000269 RID: 617
		internal byte data_type;

		// Token: 0x0400026A RID: 618
		internal byte method;

		// Token: 0x0400026B RID: 619
		internal int last_flush;

		// Token: 0x0400026C RID: 620
		internal int w_size;

		// Token: 0x0400026D RID: 621
		internal int w_bits;

		// Token: 0x0400026E RID: 622
		internal int w_mask;

		// Token: 0x0400026F RID: 623
		internal byte[] window;

		// Token: 0x04000270 RID: 624
		internal int window_size;

		// Token: 0x04000271 RID: 625
		internal short[] prev;

		// Token: 0x04000272 RID: 626
		internal short[] head;

		// Token: 0x04000273 RID: 627
		internal int ins_h;

		// Token: 0x04000274 RID: 628
		internal int hash_size;

		// Token: 0x04000275 RID: 629
		internal int hash_bits;

		// Token: 0x04000276 RID: 630
		internal int hash_mask;

		// Token: 0x04000277 RID: 631
		internal int hash_shift;

		// Token: 0x04000278 RID: 632
		internal int block_start;

		// Token: 0x04000279 RID: 633
		internal int match_length;

		// Token: 0x0400027A RID: 634
		internal int prev_match;

		// Token: 0x0400027B RID: 635
		internal int match_available;

		// Token: 0x0400027C RID: 636
		internal int strstart;

		// Token: 0x0400027D RID: 637
		internal int match_start;

		// Token: 0x0400027E RID: 638
		internal int lookahead;

		// Token: 0x0400027F RID: 639
		internal int prev_length;

		// Token: 0x04000280 RID: 640
		internal int max_chain_length;

		// Token: 0x04000281 RID: 641
		internal int max_lazy_match;

		// Token: 0x04000282 RID: 642
		internal int level;

		// Token: 0x04000283 RID: 643
		internal int strategy;

		// Token: 0x04000284 RID: 644
		internal int good_match;

		// Token: 0x04000285 RID: 645
		internal int nice_match;

		// Token: 0x04000286 RID: 646
		internal short[] dyn_ltree;

		// Token: 0x04000287 RID: 647
		internal short[] dyn_dtree;

		// Token: 0x04000288 RID: 648
		internal short[] bl_tree;

		// Token: 0x04000289 RID: 649
		internal Tree l_desc = new Tree();

		// Token: 0x0400028A RID: 650
		internal Tree d_desc = new Tree();

		// Token: 0x0400028B RID: 651
		internal Tree bl_desc = new Tree();

		// Token: 0x0400028C RID: 652
		internal short[] bl_count = new short[16];

		// Token: 0x0400028D RID: 653
		internal int[] heap = new int[2 * Deflate.L_CODES + 1];

		// Token: 0x0400028E RID: 654
		internal int heap_len;

		// Token: 0x0400028F RID: 655
		internal int heap_max;

		// Token: 0x04000290 RID: 656
		internal byte[] depth = new byte[2 * Deflate.L_CODES + 1];

		// Token: 0x04000291 RID: 657
		internal int l_buf;

		// Token: 0x04000292 RID: 658
		internal int lit_bufsize;

		// Token: 0x04000293 RID: 659
		internal int last_lit;

		// Token: 0x04000294 RID: 660
		internal int d_buf;

		// Token: 0x04000295 RID: 661
		internal int opt_len;

		// Token: 0x04000296 RID: 662
		internal int static_len;

		// Token: 0x04000297 RID: 663
		internal int matches;

		// Token: 0x04000298 RID: 664
		internal int last_eob_len;

		// Token: 0x04000299 RID: 665
		internal short bi_buf;

		// Token: 0x0400029A RID: 666
		internal int bi_valid;

		// Token: 0x0200003D RID: 61
		internal class Config
		{
			// Token: 0x06000370 RID: 880 RVA: 0x00015B05 File Offset: 0x00014B05
			internal Config(int good_length, int max_lazy, int nice_length, int max_chain, int func)
			{
				this.good_length = good_length;
				this.max_lazy = max_lazy;
				this.nice_length = nice_length;
				this.max_chain = max_chain;
				this.func = func;
			}

			// Token: 0x0400029B RID: 667
			internal int good_length;

			// Token: 0x0400029C RID: 668
			internal int max_lazy;

			// Token: 0x0400029D RID: 669
			internal int nice_length;

			// Token: 0x0400029E RID: 670
			internal int max_chain;

			// Token: 0x0400029F RID: 671
			internal int func;
		}
	}
}
