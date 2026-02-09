using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000020 RID: 32
	public class JC_FamilyInfos
	{
		// Token: 0x060001F7 RID: 503 RVA: 0x000091CC File Offset: 0x000081CC
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000091EC File Offset: 0x000081EC
		public bool Add(JC_FamilyInfos model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000920C File Offset: 0x0000820C
		public bool Update(JC_FamilyInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000922C File Offset: 0x0000822C
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000924C File Offset: 0x0000824C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00009274 File Offset: 0x00008274
		public JC_FamilyInfos GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00009294 File Offset: 0x00008294
		public JC_FamilyInfos GetModel(string Name, string MobilePhone)
		{
			return this.dal.GetModel(Name, MobilePhone);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000092B4 File Offset: 0x000082B4
		public JC_FamilyInfos GetModel(Guid ID, Guid StuId)
		{
			return this.dal.GetModel(ID, StuId);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000092D4 File Offset: 0x000082D4
		public JC_FamilyInfos GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_FamilyInfosModel-" + ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ID);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (JC_FamilyInfos)obj;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00009370 File Offset: 0x00008370
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00009390 File Offset: 0x00008390
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x000093B0 File Offset: 0x000083B0
		public List<JC_FamilyInfos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x000093E4 File Offset: 0x000083E4
		public List<JC_FamilyInfos> DataTableToList(DataTable dt)
		{
			List<JC_FamilyInfos> list = new List<JC_FamilyInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_FamilyInfos jc_FamilyInfos = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_FamilyInfos != null)
					{
						list.Add(jc_FamilyInfos);
					}
				}
			}
			return list;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000945C File Offset: 0x0000845C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000947C File Offset: 0x0000847C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000949C File Offset: 0x0000849C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000094C0 File Offset: 0x000084C0
		public DataSet GetFamily(int columnId, string keyword, List<string> classIdList)
		{
			return this.dal.GetFamily(columnId, keyword, classIdList);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000094E0 File Offset: 0x000084E0
		public DataSet GetFamily(int columnId, string keyword, Guid gradeId)
		{
			return this.dal.GetFamily(columnId, keyword, gradeId);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00009500 File Offset: 0x00008500
		public JC_FamilyInfos GetModelByUserId(string UserId)
		{
			return this.dal.GetModelByUserId(UserId);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00009520 File Offset: 0x00008520
		public DataSet GetListByStudentId(string strWhere)
		{
			return this.dal.GetListByStudentId(DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00009544 File Offset: 0x00008544
		public int GetRecordStuFamily(string strWhere)
		{
			return this.dal.GetRecordStuFamily(strWhere);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00009564 File Offset: 0x00008564
		public bool AddStuFamily(Guid StudentId, Guid FamilyId, string Relation)
		{
			return this.dal.AddStuFamily(StudentId, FamilyId, Relation);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x000095BC File Offset: 0x000085BC
		public string GetUserNameByTelPhone(string TelPhone)
		{
			string result;
			if (TelPhone.Length > 0)
			{
				char[] array = new char[]
				{
					'A',
					'B',
					'C',
					'D',
					'E',
					'F',
					'G',
					'H',
					'I',
					'J',
					'K',
					'L',
					'M',
					'N',
					'O',
					'P',
					'Q',
					'R',
					'S',
					'T',
					'U',
					'V',
					'W',
					'X',
					'Y',
					'Z'
				};
				Random random = new Random(~(int)DateTime.Now.Ticks);
				int num = random.Next(0, 25);
				result = array[num] + TelPhone;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000962C File Offset: 0x0000862C
		public DataSet GetListByStudentId(Guid studentId)
		{
			return this.dal.GetListByStudentId(studentId);
		}

		// Token: 0x0400001F RID: 31
		private readonly IJC_FamilyInfos dal = DataAccess.CreateJC_FamilyInfos();
	}
}
