using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000053 RID: 83
	public class PKC_Tests : IPKC_Tests
	{
		// Token: 0x06000496 RID: 1174 RVA: 0x00050220 File Offset: 0x0004E420
		public bool Exists(Guid TestId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from PKC_Tests");
			stringBuilder.Append(" where TestId=@TestId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00050288 File Offset: 0x0004E488
		public bool Add(PKC_Tests model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into PKC_Tests(");
			stringBuilder.Append("TestId,TestTitle,TestAddDate,IsEnabled,IsStart,UserId,TestStartDate,TestEndDate,TestInstruction,IsOlnyIp,IsShowFen,IsJiShi,DisplayStyle,CourseId,QualificationId,IsCrack,CrackTime,OnceTestId,ColumnId,ColumnPath,ClassId,GradeId,BaomingId,TermId,PropertyCode,InvigilatorNum,TestSubjectCode,TypeCode,IsJoinEnrollment,SchoolYear)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@TestId,@TestTitle,@TestAddDate,@IsEnabled,@IsStart,@UserId,@TestStartDate,@TestEndDate,@TestInstruction,@IsOlnyIp,@IsShowFen,@IsJiShi,@DisplayStyle,@CourseId,@QualificationId,@IsCrack,@CrackTime,@OnceTestId,@ColumnId,@ColumnPath,@ClassId,@GradeId,@BaomingId,@TermId,@PropertyCode,@InvigilatorNum,@TestSubjectCode,@TypeCode,@IsJoinEnrollment,@SchoolYear)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestTitle", SqlDbType.NVarChar, 200),
				new SqlParameter("@TestAddDate", SqlDbType.DateTime),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@IsStart", SqlDbType.Bit, 1),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestStartDate", SqlDbType.DateTime),
				new SqlParameter("@TestEndDate", SqlDbType.DateTime),
				new SqlParameter("@TestInstruction", SqlDbType.Text),
				new SqlParameter("@IsOlnyIp", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowFen", SqlDbType.Bit, 1),
				new SqlParameter("@IsJiShi", SqlDbType.Bit, 1),
				new SqlParameter("@DisplayStyle", SqlDbType.Int, 4),
				new SqlParameter("@CourseId", SqlDbType.Int, 4),
				new SqlParameter("@QualificationId", SqlDbType.Int, 4),
				new SqlParameter("@IsCrack", SqlDbType.Bit, 1),
				new SqlParameter("@CrackTime", SqlDbType.DateTime),
				new SqlParameter("@OnceTestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BaomingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@InvigilatorNum", SqlDbType.Int, 4),
				new SqlParameter("@TestSubjectCode", SqlDbType.NVarChar, 255),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsJoinEnrollment", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.TestId;
			array[1].Value = model.TestTitle;
			array[2].Value = model.TestAddDate;
			array[3].Value = model.IsEnabled;
			array[4].Value = model.IsStart;
			array[5].Value = model.UserId;
			array[6].Value = model.TestStartDate;
			array[7].Value = model.TestEndDate;
			array[8].Value = model.TestInstruction;
			array[9].Value = model.IsOlnyIp;
			array[10].Value = model.IsShowFen;
			array[11].Value = model.IsJiShi;
			array[12].Value = model.DisplayStyle;
			array[13].Value = model.CourseId;
			array[14].Value = model.QualificationId;
			array[15].Value = model.IsCrack;
			array[16].Value = model.CrackTime;
			array[17].Value = model.CourseId;
			array[18].Value = model.ColumnId;
			array[19].Value = model.ColumnPath;
			array[20].Value = model.ClassId;
			array[21].Value = model.GradeId;
			array[22].Value = model.BaomingId;
			array[23].Value = model.TermId;
			array[24].Value = model.PropertyCode;
			array[25].Value = model.InvigilatorNum;
			array[26].Value = model.TestSubjectCode;
			array[27].Value = model.TypeCode;
			array[28].Value = model.IsJoinEnrollment;
			array[29].Value = model.SchoolYear;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0005075C File Offset: 0x0004E95C
		public bool Update(PKC_Tests model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update PKC_Tests set ");
			stringBuilder.Append("TestTitle=@TestTitle,");
			stringBuilder.Append("TestAddDate=@TestAddDate,");
			stringBuilder.Append("IsEnabled=@IsEnabled,");
			stringBuilder.Append("IsStart=@IsStart,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("TestStartDate=@TestStartDate,");
			stringBuilder.Append("TestEndDate=@TestEndDate,");
			stringBuilder.Append("TestInstruction=@TestInstruction,");
			stringBuilder.Append("IsOlnyIp=@IsOlnyIp,");
			stringBuilder.Append("IsShowFen=@IsShowFen,");
			stringBuilder.Append("IsJiShi=@IsJiShi,");
			stringBuilder.Append("DisplayStyle=@DisplayStyle,");
			stringBuilder.Append("CourseId=@CourseId,");
			stringBuilder.Append("QualificationId=@QualificationId,");
			stringBuilder.Append("IsCrack=@IsCrack,");
			stringBuilder.Append("CrackTime=@CrackTime,");
			stringBuilder.Append("OnceTestId=@OnceTestId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("BaomingId=@BaomingId,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("PropertyCode=@PropertyCode,");
			stringBuilder.Append("InvigilatorNum=@InvigilatorNum,");
			stringBuilder.Append("TestSubjectCode=@TestSubjectCode,");
			stringBuilder.Append("TypeCode=@TypeCode,");
			stringBuilder.Append("IsJoinEnrollment=@IsJoinEnrollment,");
			stringBuilder.Append("SchoolYear=@SchoolYear");
			stringBuilder.Append(" where TestId=@TestId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestTitle", SqlDbType.NVarChar, 200),
				new SqlParameter("@TestAddDate", SqlDbType.DateTime),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@IsStart", SqlDbType.Bit, 1),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestStartDate", SqlDbType.DateTime),
				new SqlParameter("@TestEndDate", SqlDbType.DateTime),
				new SqlParameter("@TestInstruction", SqlDbType.Text),
				new SqlParameter("@IsOlnyIp", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowFen", SqlDbType.Bit, 1),
				new SqlParameter("@IsJiShi", SqlDbType.Bit, 1),
				new SqlParameter("@DisplayStyle", SqlDbType.Int, 4),
				new SqlParameter("@CourseId", SqlDbType.Int, 4),
				new SqlParameter("@QualificationId", SqlDbType.Int, 4),
				new SqlParameter("@IsCrack", SqlDbType.Bit, 1),
				new SqlParameter("@CrackTime", SqlDbType.DateTime),
				new SqlParameter("@OnceTestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BaomingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@InvigilatorNum", SqlDbType.Int, 4),
				new SqlParameter("@TestSubjectCode", SqlDbType.NVarChar, 255),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsJoinEnrollment", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.TestTitle;
			array[1].Value = model.TestAddDate;
			array[2].Value = model.IsEnabled;
			array[3].Value = model.IsStart;
			array[4].Value = model.UserId;
			array[5].Value = model.TestStartDate;
			array[6].Value = model.TestEndDate;
			array[7].Value = model.TestInstruction;
			array[8].Value = model.IsOlnyIp;
			array[9].Value = model.IsShowFen;
			array[10].Value = model.IsJiShi;
			array[11].Value = model.DisplayStyle;
			array[12].Value = model.CourseId;
			array[13].Value = model.QualificationId;
			array[14].Value = model.IsCrack;
			array[15].Value = model.CrackTime;
			array[16].Value = model.OnceTestId;
			array[17].Value = model.ColumnId;
			array[18].Value = model.ColumnPath;
			array[19].Value = model.ClassId;
			array[20].Value = model.GradeId;
			array[21].Value = model.BaomingId;
			array[22].Value = model.TermId;
			array[23].Value = model.PropertyCode;
			array[24].Value = model.InvigilatorNum;
			array[25].Value = model.TestSubjectCode;
			array[26].Value = model.TypeCode;
			array[27].Value = model.IsJoinEnrollment;
			array[28].Value = model.SchoolYear;
			array[29].Value = model.TestId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00050D74 File Offset: 0x0004EF74
		public bool Delete(Guid TestId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_Tests ");
			stringBuilder.Append(" where TestId=@TestId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00050DF4 File Offset: 0x0004EFF4
		public bool DeleteList(string TestIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_Tests ");
			stringBuilder.Append(" where TestId in (" + TestIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00050E50 File Offset: 0x0004F050
		public PKC_Tests GetModel(Guid TestId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 TestId,TestTitle,TestAddDate,IsEnabled,IsStart,UserId,TestStartDate,TestEndDate,TestInstruction,IsOlnyIp,IsShowFen,IsJiShi,DisplayStyle,CourseId,QualificationId,IsCrack,CrackTime,OnceTestId,ColumnId,ColumnPath,ClassId,GradeId,BaomingId,TermId,PropertyCode,InvigilatorNum,TestSubjectCode,TypeCode,IsJoinEnrollment,SchoolYear from PKC_Tests ");
			stringBuilder.Append(" where TestId=@TestId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestId;
			PKC_Tests pkc_Tests = new PKC_Tests();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			PKC_Tests result;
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

		// Token: 0x0600049C RID: 1180 RVA: 0x00050F08 File Offset: 0x0004F108
		public PKC_Tests DataRowToModel(DataRow row)
		{
			PKC_Tests pkc_Tests = new PKC_Tests();
			if (row != null)
			{
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					pkc_Tests.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["TestTitle"] != null)
				{
					pkc_Tests.TestTitle = row["TestTitle"].ToString();
				}
				if (row["TestAddDate"] != null && row["TestAddDate"].ToString() != "")
				{
					pkc_Tests.TestAddDate = new DateTime?(DateTime.Parse(row["TestAddDate"].ToString()));
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						pkc_Tests.IsEnabled = true;
					}
					else
					{
						pkc_Tests.IsEnabled = false;
					}
				}
				if (row["IsStart"] != null && row["IsStart"].ToString() != "")
				{
					if (row["IsStart"].ToString() == "1" || row["IsStart"].ToString().ToLower() == "true")
					{
						pkc_Tests.IsStart = true;
					}
					else
					{
						pkc_Tests.IsStart = false;
					}
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					pkc_Tests.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["TestStartDate"] != null && row["TestStartDate"].ToString() != "")
				{
					pkc_Tests.TestStartDate = new DateTime?(DateTime.Parse(row["TestStartDate"].ToString()));
				}
				if (row["TestEndDate"] != null && row["TestEndDate"].ToString() != "")
				{
					pkc_Tests.TestEndDate = new DateTime?(DateTime.Parse(row["TestEndDate"].ToString()));
				}
				if (row["TestInstruction"] != null)
				{
					pkc_Tests.TestInstruction = row["TestInstruction"].ToString();
				}
				if (row["IsOlnyIp"] != null && row["IsOlnyIp"].ToString() != "")
				{
					if (row["IsOlnyIp"].ToString() == "1" || row["IsOlnyIp"].ToString().ToLower() == "true")
					{
						pkc_Tests.IsOlnyIp = true;
					}
					else
					{
						pkc_Tests.IsOlnyIp = false;
					}
				}
				if (row["IsShowFen"] != null && row["IsShowFen"].ToString() != "")
				{
					if (row["IsShowFen"].ToString() == "1" || row["IsShowFen"].ToString().ToLower() == "true")
					{
						pkc_Tests.IsShowFen = true;
					}
					else
					{
						pkc_Tests.IsShowFen = false;
					}
				}
				if (row["IsJiShi"] != null && row["IsJiShi"].ToString() != "")
				{
					if (row["IsJiShi"].ToString() == "1" || row["IsJiShi"].ToString().ToLower() == "true")
					{
						pkc_Tests.IsJiShi = true;
					}
					else
					{
						pkc_Tests.IsJiShi = false;
					}
				}
				if (row["DisplayStyle"] != null && row["DisplayStyle"].ToString() != "")
				{
					pkc_Tests.DisplayStyle = new int?(int.Parse(row["DisplayStyle"].ToString()));
				}
				if (row["CourseId"] != null && row["CourseId"].ToString() != "")
				{
					pkc_Tests.CourseId = new int?(int.Parse(row["CourseId"].ToString()));
				}
				if (row["QualificationId"] != null && row["QualificationId"].ToString() != "")
				{
					pkc_Tests.QualificationId = new int?(int.Parse(row["QualificationId"].ToString()));
				}
				if (row["IsCrack"] != null && row["IsCrack"].ToString() != "")
				{
					if (row["IsCrack"].ToString() == "1" || row["IsCrack"].ToString().ToLower() == "true")
					{
						pkc_Tests.IsCrack = true;
					}
					else
					{
						pkc_Tests.IsCrack = false;
					}
				}
				if (row["CrackTime"] != null && row["CrackTime"].ToString() != "")
				{
					pkc_Tests.CrackTime = new DateTime?(DateTime.Parse(row["CrackTime"].ToString()));
				}
				if (row["OnceTestId"] != null && row["OnceTestId"].ToString() != "")
				{
					pkc_Tests.OnceTestId = new Guid(row["OnceTestId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					pkc_Tests.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					pkc_Tests.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					pkc_Tests.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					pkc_Tests.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["BaomingId"] != null && row["BaomingId"].ToString() != "")
				{
					pkc_Tests.BaomingId = new Guid(row["BaomingId"].ToString());
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					pkc_Tests.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["PropertyCode"] != null)
				{
					pkc_Tests.PropertyCode = row["PropertyCode"].ToString();
				}
				if (row["InvigilatorNum"] != null && row["InvigilatorNum"].ToString() != "")
				{
					pkc_Tests.InvigilatorNum = new int?(int.Parse(row["InvigilatorNum"].ToString()));
				}
				if (row["TestSubjectCode"] != null)
				{
					pkc_Tests.TestSubjectCode = row["TestSubjectCode"].ToString();
				}
				if (row["TypeCode"] != null)
				{
					pkc_Tests.TypeCode = row["TypeCode"].ToString();
				}
				if (row["IsJoinEnrollment"] != null && row["IsJoinEnrollment"].ToString() != "")
				{
					if (row["IsJoinEnrollment"].ToString() == "1" || row["IsJoinEnrollment"].ToString().ToLower() == "true")
					{
						pkc_Tests.IsJoinEnrollment = true;
					}
					else
					{
						pkc_Tests.IsJoinEnrollment = false;
					}
				}
				if (row["SchoolYear"] != null)
				{
					pkc_Tests.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return pkc_Tests;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00051978 File Offset: 0x0004FB78
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TestId,TestTitle,TestAddDate,IsEnabled,IsStart,UserId,TestStartDate,TestEndDate,TestInstruction,IsOlnyIp,IsShowFen,IsJiShi,DisplayStyle,CourseId,QualificationId,IsCrack,CrackTime,OnceTestId,ColumnId,ColumnPath,ClassId,GradeId,BaomingId,TermId,PropertyCode,InvigilatorNum,TestSubjectCode,TypeCode,IsJoinEnrollment,SchoolYear ");
			stringBuilder.Append(" FROM PKC_Tests ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000519E0 File Offset: 0x0004FBE0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TestId,TestTitle,TestAddDate,IsEnabled,IsStart,UserId,TestStartDate,TestEndDate,TestInstruction,IsOlnyIp,IsShowFen,IsJiShi,DisplayStyle,CourseId,QualificationId,IsCrack,CrackTime,OnceTestId,ColumnId,ColumnPath,ClassId,GradeId,BaomingId,TermId,PropertyCode,InvigilatorNum,TestSubjectCode,TypeCode,IsJoinEnrollment,SchoolYear ");
			stringBuilder.Append(" FROM PKC_Tests ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00051A8C File Offset: 0x0004FC8C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM PKC_Tests ");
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

		// Token: 0x060004A0 RID: 1184 RVA: 0x00051B00 File Offset: 0x0004FD00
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
				stringBuilder.Append("order by T.TestId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from PKC_Tests T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
