<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form2))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        txt_nome = New TextBox()
        txt_descricao = New TextBox()
        txt_marca = New TextBox()
        img_foto = New PictureBox()
        txt_quantidade = New TextBox()
        txt_custo = New TextBox()
        txt_venda = New TextBox()
        txt_categoria = New TextBox()
        cmb_data_lote = New DateTimePicker()
        dgv_dados = New DataGridView()
        ToolStrip1 = New ToolStrip()
        ToolStripLabel1 = New ToolStripLabel()
        txt_buscar = New ToolStripTextBox()
        ToolStripLabel2 = New ToolStripLabel()
        cmb_campo = New ToolStripComboBox()
        ToolStripLabel3 = New ToolStripLabel()
        Brn_gravar = New ToolStripButton()
        OpenFileDialog1 = New OpenFileDialog()
        ID = New DataGridViewTextBoxColumn()
        Nome = New DataGridViewTextBoxColumn()
        Descricao = New DataGridViewTextBoxColumn()
        Data_lote = New DataGridViewTextBoxColumn()
        Categoria = New DataGridViewTextBoxColumn()
        Marca = New DataGridViewTextBoxColumn()
        Quantidade = New DataGridViewTextBoxColumn()
        Preco_custo = New DataGridViewTextBoxColumn()
        Preco_venda = New DataGridViewTextBoxColumn()
        Imagem = New DataGridViewTextBoxColumn()
        Margem_lucro = New DataGridViewTextBoxColumn()
        CType(img_foto, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgv_dados, ComponentModel.ISupportInitialize).BeginInit()
        ToolStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.Location = New Point(67, 70)
        Label1.Name = "Label1"
        Label1.Size = New Size(189, 37)
        Label1.TabIndex = 0
        Label1.Text = "Nome do Item"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.Location = New Point(67, 192)
        Label2.Name = "Label2"
        Label2.Size = New Size(131, 37)
        Label2.TabIndex = 1
        Label2.Text = "Descrição"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.Location = New Point(915, 460)
        Label3.Name = "Label3"
        Label3.Size = New Size(171, 37)
        Label3.TabIndex = 2
        Label3.Text = "Data do Lote"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.Location = New Point(726, 70)
        Label4.Name = "Label4"
        Label4.Size = New Size(133, 37)
        Label4.TabIndex = 3
        Label4.Text = "Categoria"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label5.Location = New Point(67, 322)
        Label5.Name = "Label5"
        Label5.Size = New Size(237, 37)
        Label5.TabIndex = 4
        Label5.Text = "Marca / Fabricante"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label6.Location = New Point(67, 460)
        Label6.Name = "Label6"
        Label6.Size = New Size(286, 37)
        Label6.TabIndex = 5
        Label6.Text = "Quantidade disponível"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label7.Location = New Point(426, 460)
        Label7.Name = "Label7"
        Label7.Size = New Size(190, 37)
        Label7.TabIndex = 6
        Label7.Text = "Preço de custo"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label8.Location = New Point(660, 460)
        Label8.Name = "Label8"
        Label8.Size = New Size(199, 37)
        Label8.TabIndex = 7
        Label8.Text = "Preço de venda"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label9.Location = New Point(1399, 29)
        Label9.Name = "Label9"
        Label9.Size = New Size(214, 37)
        Label9.TabIndex = 8
        Label9.Text = "Foto do produto"
        ' 
        ' txt_nome
        ' 
        txt_nome.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        txt_nome.Location = New Point(67, 130)
        txt_nome.Name = "txt_nome"
        txt_nome.Size = New Size(499, 43)
        txt_nome.TabIndex = 9
        ' 
        ' txt_descricao
        ' 
        txt_descricao.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        txt_descricao.Location = New Point(67, 250)
        txt_descricao.Name = "txt_descricao"
        txt_descricao.Size = New Size(1019, 43)
        txt_descricao.TabIndex = 10
        ' 
        ' txt_marca
        ' 
        txt_marca.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        txt_marca.Location = New Point(67, 388)
        txt_marca.Name = "txt_marca"
        txt_marca.Size = New Size(499, 43)
        txt_marca.TabIndex = 11
        ' 
        ' img_foto
        ' 
        img_foto.BackgroundImage = CType(resources.GetObject("img_foto.BackgroundImage"), Image)
        img_foto.BackgroundImageLayout = ImageLayout.Stretch
        img_foto.Location = New Point(1385, 109)
        img_foto.Name = "img_foto"
        img_foto.Size = New Size(250, 250)
        img_foto.TabIndex = 12
        img_foto.TabStop = False
        ' 
        ' txt_quantidade
        ' 
        txt_quantidade.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        txt_quantidade.Location = New Point(68, 524)
        txt_quantidade.Name = "txt_quantidade"
        txt_quantidade.Size = New Size(100, 43)
        txt_quantidade.TabIndex = 13
        ' 
        ' txt_custo
        ' 
        txt_custo.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        txt_custo.Location = New Point(426, 529)
        txt_custo.Name = "txt_custo"
        txt_custo.Size = New Size(190, 43)
        txt_custo.TabIndex = 14
        ' 
        ' txt_venda
        ' 
        txt_venda.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        txt_venda.Location = New Point(660, 529)
        txt_venda.Name = "txt_venda"
        txt_venda.Size = New Size(199, 43)
        txt_venda.TabIndex = 15
        ' 
        ' txt_categoria
        ' 
        txt_categoria.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        txt_categoria.Location = New Point(721, 132)
        txt_categoria.Name = "txt_categoria"
        txt_categoria.Size = New Size(365, 43)
        txt_categoria.TabIndex = 16
        ' 
        ' cmb_data_lote
        ' 
        cmb_data_lote.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point)
        cmb_data_lote.Format = DateTimePickerFormat.Short
        cmb_data_lote.Location = New Point(915, 527)
        cmb_data_lote.Name = "cmb_data_lote"
        cmb_data_lote.Size = New Size(171, 43)
        cmb_data_lote.TabIndex = 17
        cmb_data_lote.Value = New Date(2026, 3, 17, 0, 0, 0, 0)
        ' 
        ' dgv_dados
        ' 
        dgv_dados.AllowUserToOrderColumns = True
        dgv_dados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_dados.Columns.AddRange(New DataGridViewColumn() {ID, Nome, Descricao, Data_lote, Categoria, Marca, Quantidade, Preco_custo, Preco_venda, Imagem, Margem_lucro})
        dgv_dados.Location = New Point(78, 636)
        dgv_dados.Name = "dgv_dados"
        dgv_dados.RowTemplate.Height = 25
        dgv_dados.Size = New Size(1769, 380)
        dgv_dados.TabIndex = 18
        ' 
        ' ToolStrip1
        ' 
        ToolStrip1.Items.AddRange(New ToolStripItem() {ToolStripLabel1, txt_buscar, ToolStripLabel2, cmb_campo, ToolStripLabel3, Brn_gravar})
        ToolStrip1.Location = New Point(0, 0)
        ToolStrip1.Name = "ToolStrip1"
        ToolStrip1.Size = New Size(1904, 25)
        ToolStrip1.TabIndex = 19
        ToolStrip1.Text = "ToolStrip1"
        ' 
        ' ToolStripLabel1
        ' 
        ToolStripLabel1.Name = "ToolStripLabel1"
        ToolStripLabel1.Size = New Size(185, 22)
        ToolStripLabel1.Text = "Digite um parâmetro de pesquisa:"
        ' 
        ' txt_buscar
        ' 
        txt_buscar.Name = "txt_buscar"
        txt_buscar.Size = New Size(100, 25)
        ' 
        ' ToolStripLabel2
        ' 
        ToolStripLabel2.Name = "ToolStripLabel2"
        ToolStripLabel2.Size = New Size(61, 22)
        ToolStripLabel2.Text = "Categoria:"
        ' 
        ' cmb_campo
        ' 
        cmb_campo.Name = "cmb_campo"
        cmb_campo.Size = New Size(121, 25)
        ' 
        ' ToolStripLabel3
        ' 
        ToolStripLabel3.Name = "ToolStripLabel3"
        ToolStripLabel3.Size = New Size(41, 22)
        ToolStripLabel3.Text = "Gravar"
        ' 
        ' Brn_gravar
        ' 
        Brn_gravar.DisplayStyle = ToolStripItemDisplayStyle.Image
        Brn_gravar.Image = CType(resources.GetObject("Brn_gravar.Image"), Image)
        Brn_gravar.ImageTransparentColor = Color.Magenta
        Brn_gravar.Name = "Brn_gravar"
        Brn_gravar.Size = New Size(23, 22)
        Brn_gravar.Text = "ToolStripButton1"
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' ID
        ' 
        ID.HeaderText = "ID"
        ID.Name = "ID"
        ' 
        ' Nome
        ' 
        Nome.HeaderText = "Nome"
        Nome.Name = "Nome"
        ' 
        ' Descricao
        ' 
        Descricao.HeaderText = "Descricao"
        Descricao.Name = "Descricao"
        ' 
        ' Data_lote
        ' 
        Data_lote.HeaderText = "Data_lote"
        Data_lote.Name = "Data_lote"
        ' 
        ' Categoria
        ' 
        Categoria.HeaderText = "Categoria"
        Categoria.Name = "Categoria"
        ' 
        ' Marca
        ' 
        Marca.HeaderText = "Marca"
        Marca.Name = "Marca"
        ' 
        ' Quantidade
        ' 
        Quantidade.HeaderText = "Quantidade"
        Quantidade.Name = "Quantidade"
        ' 
        ' Preco_custo
        ' 
        Preco_custo.HeaderText = "Preco_custo"
        Preco_custo.Name = "Preco_custo"
        ' 
        ' Preco_venda
        ' 
        Preco_venda.HeaderText = "Preco_venda"
        Preco_venda.Name = "Preco_venda"
        ' 
        ' Imagem
        ' 
        Imagem.HeaderText = "Imagem"
        Imagem.Name = "Imagem"
        ' 
        ' Margem_lucro
        ' 
        Margem_lucro.HeaderText = "Margem_lucro"
        Margem_lucro.Name = "Margem_lucro"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1904, 1041)
        Controls.Add(ToolStrip1)
        Controls.Add(dgv_dados)
        Controls.Add(cmb_data_lote)
        Controls.Add(txt_categoria)
        Controls.Add(txt_venda)
        Controls.Add(txt_custo)
        Controls.Add(txt_quantidade)
        Controls.Add(img_foto)
        Controls.Add(txt_marca)
        Controls.Add(txt_descricao)
        Controls.Add(txt_nome)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form2"
        Text = "Form2"
        CType(img_foto, ComponentModel.ISupportInitialize).EndInit()
        CType(dgv_dados, ComponentModel.ISupportInitialize).EndInit()
        ToolStrip1.ResumeLayout(False)
        ToolStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_nome As TextBox
    Friend WithEvents txt_descricao As TextBox
    Friend WithEvents txt_marca As TextBox
    Friend WithEvents img_foto As PictureBox
    Friend WithEvents txt_quantidade As TextBox
    Friend WithEvents txt_custo As TextBox
    Friend WithEvents txt_venda As TextBox
    Friend WithEvents txt_categoria As TextBox
    Friend WithEvents cmb_data_lote As DateTimePicker
    Friend WithEvents dgv_dados As DataGridView
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ToolStripLabel1 As ToolStripLabel
    Friend WithEvents txt_buscar As ToolStripTextBox
    Friend WithEvents ToolStripLabel2 As ToolStripLabel
    Friend WithEvents cmb_campo As ToolStripComboBox
    Friend WithEvents ToolStripLabel3 As ToolStripLabel
    Friend WithEvents Brn_gravar As ToolStripButton
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents ID As DataGridViewTextBoxColumn
    Friend WithEvents Nome As DataGridViewTextBoxColumn
    Friend WithEvents Descricao As DataGridViewTextBoxColumn
    Friend WithEvents Data_lote As DataGridViewTextBoxColumn
    Friend WithEvents Categoria As DataGridViewTextBoxColumn
    Friend WithEvents Marca As DataGridViewTextBoxColumn
    Friend WithEvents Quantidade As DataGridViewTextBoxColumn
    Friend WithEvents Preco_custo As DataGridViewTextBoxColumn
    Friend WithEvents Preco_venda As DataGridViewTextBoxColumn
    Friend WithEvents Imagem As DataGridViewTextBoxColumn
    Friend WithEvents Margem_lucro As DataGridViewTextBoxColumn
End Class
