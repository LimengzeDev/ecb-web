using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200001E RID: 30
	public class JC_EC_User
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x000082E4 File Offset: 0x000072E4
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00008304 File Offset: 0x00007304
		public bool Add(JC_EC_User model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00008324 File Offset: 0x00007324
		public bool Update(JC_EC_User model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00008344 File Offset: 0x00007344
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00008364 File Offset: 0x00007364
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000838C File Offset: 0x0000738C
		public JC_EC_User GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000083AC File Offset: 0x000073AC
		public JC_EC_User GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_EC_UserModel-" + ID;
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
			return (JC_EC_User)obj;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00008448 File Offset: 0x00007448
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00008468 File Offset: 0x00007468
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00008488 File Offset: 0x00007488
		public List<JC_EC_User> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000084BC File Offset: 0x000074BC
		public List<JC_EC_User> DataTableToList(DataTable dt)
		{
			List<JC_EC_User> list = new List<JC_EC_User>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_EC_User jc_EC_User = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_EC_User != null)
					{
						list.Add(jc_EC_User);
					}
				}
			}
			return list;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00008534 File Offset: 0x00007534
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00008554 File Offset: 0x00007554
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00008574 File Offset: 0x00007574
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00008598 File Offset: 0x00007598
		public bool Delete(Guid UserID, Guid TermID)
		{
			return this.dal.Delete(UserID, TermID);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000085B8 File Offset: 0x000075B8
		public static Guid EC_UserHandler(Guid ECId, int intClass, JC_UserTimeTable modelutt)
		{
			int num = 0;
			string text = string.Empty;
			JC_UserTimeTable model = new JC_UserTimeTable().GetModel(modelutt.ID);
			if (model != null)
			{
				switch (intClass)
				{
				case 1:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class1,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class1.ToString();
					break;
				case 2:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class2,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class2.ToString();
					break;
				case 3:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class3,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class3.ToString();
					break;
				case 4:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class4,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class4.ToString();
					break;
				case 5:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class5,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class5.ToString();
					break;
				case 6:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class6,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class6.ToString();
					break;
				case 7:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class7,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class7.ToString();
					break;
				case 8:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class8,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class8.ToString();
					break;
				case 9:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class9,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class9.ToString();
					break;
				case 10:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class10,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class10.ToString();
					break;
				case 11:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class11,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class11.ToString();
					break;
				case 12:
					num = new JC_EC_User().GetRecordCount(string.Concat(new object[]
					{
						"UserId='",
						modelutt.UserID,
						"' and ElectiveCoursesId='",
						model.Class12,
						"' and GradeId ='",
						model.GradeID,
						"'"
					}));
					text = model.Class12.ToString();
					break;
				}
			}
			JC_EC_User jc_EC_User = new JC_EC_User();
			jc_EC_User.SchoolColumnID = modelutt.SchoolColumnID;
			jc_EC_User.SchoolColumnPath = modelutt.SchoolColumnPath;
			jc_EC_User.TermId = modelutt.TermID;
			jc_EC_User.SchoolYear = modelutt.SchoolYear;
			jc_EC_User.GradeId = modelutt.GradeID;
			jc_EC_User.UserId = modelutt.UserID;
			jc_EC_User.ElectiveCoursesId = ECId;
			jc_EC_User.EnrollTime = new DateTime?(DateTime.Now);
			if (num > 0)
			{
				DataSet list = new JC_EC_User().GetList(string.Concat(new object[]
				{
					"UserId='",
					jc_EC_User.UserId,
					"' and ElectiveCoursesId='",
					text,
					"' and TermId ='",
					jc_EC_User.TermId,
					"'"
				}));
				if (ECId.ToString() == "00000000-0000-0000-0000-000000000000")
				{
					for (int i = 0; i < list.Tables[0].Rows.Count; i++)
					{
						new JC_EC_User().Delete((Guid)list.Tables[0].Rows[i]["ID"]);
					}
				}
				else if (ECId.ToString() != text)
				{
					new JC_EC_User().Update(jc_EC_User);
				}
			}
			else
			{
				DataSet list = new JC_EC_User().GetList(string.Concat(new object[]
				{
					"UserId='",
					jc_EC_User.UserId,
					"' and ElectiveCoursesId='",
					jc_EC_User.ElectiveCoursesId,
					"' and TermId ='",
					jc_EC_User.TermId,
					"'"
				}));
				for (int i = 0; i < list.Tables[0].Rows.Count; i++)
				{
					new JC_EC_User().Delete((Guid)list.Tables[0].Rows[i]["ID"]);
				}
				new JC_EC_User().Add(jc_EC_User);
			}
			return ECId;
		}

		// Token: 0x0400001D RID: 29
		private readonly IJC_EC_User dal = DataAccess.CreateJC_EC_User();
	}
}
