<%@ Page Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" Title="Untitled Page" %>

<%@ Register Assembly="EeekSoft.Web.ColumnLayout" Namespace="EeekSoft.Web.Controls"
    TagPrefix="cc1" %>



<asp:Content ID="contentBody1" ContentPlaceHolderID="ContentBody" runat="Server">
    <table cellpadding="5" cellspacing="5" width="800">
        <tr>
            <td>
                <cc1:ColumnControl ID="ColumnControl1" runat="server" ColumnCount="4" RenderMode="TableFixed">
                    <asp:Repeater ID="rptAds" runat="server">
                        <ItemTemplate>
                            <div style="padding:3px;background: #ccffff;">
                                <b>
                                    <%# DataBinder.Eval(Container.DataItem, "TypeName")%></b><br>
                                <%# DataBinder.Eval(Container.DataItem, "TypeDetail")%>
                            </div>
                            <asp:Repeater ID="rptSubAds" DataSource='<%# ((System.Data.DataRowView)(Container.DataItem)).Row.GetChildRows("Ads_Type") %>'
                                runat="server">
                                <ItemTemplate>
                                    <div style="padding:3px;text-align:justify;cursor:pointer;" onmouseover="this.style.background='#f0f0f0';" onmouseout="this.style.background='#ffffff';">
                                        <%# ((System.Data.DataRow)(Container.DataItem)).ItemArray[1] %>
                                        <b>
                                            <%# ((System.Data.DataRow)(Container.DataItem)).ItemArray[2] %></b></div>
                                </ItemTemplate>
                                <SeparatorTemplate>
                                <hr style="border:dotted 1px #999999;"/>
                                </SeparatorTemplate>
                            </asp:Repeater>
                        </ItemTemplate>
                    </asp:Repeater>
                </cc1:ColumnControl>
            </td>
        </tr>
    </table>
</asp:Content>
