using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200007A RID: 122
	public class WJDC_Items
	{
		// Token: 0x060007FE RID: 2046 RVA: 0x0008783C File Offset: 0x00085A3C
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_WJDC_Items_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x000878A0 File Offset: 0x00085AA0
		public bool Add(WJDC_Items model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@ItemType", SqlDbType.Int, 4),
				new SqlParameter("@MaxSelect", SqlDbType.Int, 4),
				new SqlParameter("@MinSelect", SqlDbType.Int, 4),
				new SqlParameter("@IsRequired", SqlDbType.Bit, 1),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.SuerveryId;
			array[2].Value = model.ItemTitle;
			array[3].Value = model.ItemType;
			array[4].Value = model.MaxSelect;
			array[5].Value = model.MinSelect;
			array[6].Value = model.IsRequired;
			array[7].Value = model.SortId;
			array[8].Value = model.ColumnId;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.TermId;
			array[11].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_WJDC_Items_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00087A88 File Offset: 0x00085C88
		public bool Update(WJDC_Items model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@ItemType", SqlDbType.Int, 4),
				new SqlParameter("@MaxSelect", SqlDbType.Int, 4),
				new SqlParameter("@MinSelect", SqlDbType.Int, 4),
				new SqlParameter("@IsRequired", SqlDbType.Bit, 1),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.SuerveryId;
			array[2].Value = model.ItemTitle;
			array[3].Value = model.ItemType;
			array[4].Value = model.MaxSelect;
			array[5].Value = model.MinSelect;
			array[6].Value = model.IsRequired;
			array[7].Value = model.SortId;
			array[8].Value = model.ColumnId;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.TermId;
			array[11].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_WJDC_Items_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00087C70 File Offset: 0x00085E70
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_WJDC_Items_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00087CD0 File Offset: 0x00085ED0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WJDC_Items ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00087D2C File Offset: 0x00085F2C
		public WJDC_Items GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			WJDC_Items wjdc_Items = new WJDC_Items();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_WJDC_Items_GetModel", array, "ds", null);
			WJDC_Items result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00087DC8 File Offset: 0x00085FC8
		public WJDC_Items DataRowToModel(DataRow row)
		{
			WJDC_Items wjdc_Items = new WJDC_Items();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wjdc_Items.Id = new Guid(row["Id"].ToString());
				}
				if (row["SuerveryId"] != null && row["SuerveryId"].ToString() != "")
				{
					wjdc_Items.SuerveryId = new Guid(row["SuerveryId"].ToString());
				}
				if (row["ItemTitle"] != null)
				{
					wjdc_Items.ItemTitle = row["ItemTitle"].ToString();
				}
				if (row["ItemType"] != null && row["ItemType"].ToString() != "")
				{
					wjdc_Items.ItemType = new int?(int.Parse(row["ItemType"].ToString()));
				}
				if (row["MaxSelect"] != null && row["MaxSelect"].ToString() != "")
				{
					wjdc_Items.MaxSelect = new int?(int.Parse(row["MaxSelect"].ToString()));
				}
				if (row["MinSelect"] != null && row["MinSelect"].ToString() != "")
				{
					wjdc_Items.MinSelect = new int?(int.Parse(row["MinSelect"].ToString()));
				}
				if (row["IsRequired"] != null && row["IsRequired"].ToString() != "")
				{
					if (row["IsRequired"].ToString() == "1" || row["IsRequired"].ToString().ToLower() == "true")
					{
						wjdc_Items.IsRequired = true;
					}
					else
					{
						wjdc_Items.IsRequired = false;
					}
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					wjdc_Items.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wjdc_Items.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wjdc_Items.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					wjdc_Items.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					wjdc_Items.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return wjdc_Items;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00088198 File Offset: 0x00086398
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM WJDC_Items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00088200 File Offset: 0x00086400
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM WJDC_Items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x000882AC File Offset: 0x000864AC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WJDC_Items ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00088320 File Offset: 0x00086520
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from WJDC_Items T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x000883E4 File Offset: 0x000865E4
		public string GetItemTypeName(int itemtype)
		{
			string result = string.Empty;
			if (Enum.IsDefined(typeof(CommonEnums.ItemType), itemtype))
			{
				result = EnumDescription.GetDescription((CommonEnums.ItemType)Enum.Parse(typeof(CommonEnums.ItemType), itemtype.ToString()));
			}
			return result;
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00088444 File Offset: 0x00086644
		public bool DeleteBySuerveryId(Guid SuerveryId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SuerveryId;
			int num = DbHelperSQL.ExecuteSql("DELETE WJDC_Items WHERE SuerveryId=@SuerveryId", array, null);
			return num > 0;
		}
	}
}
