sap.ui.define([
    "sap/ui/core/mvc/Controller",
    "sap/ui/model/json/JSONModel",
    "sap/m/MessageToast",
    "sap/m/MessageBox",
    "root/services/usuarios/UsuariosServico",
    "sap/ui/core/Fragment"
], (Controller, JSONModel, MessageToast, MessageBox, UsuariosServico, Fragment) => {
    "use strict";

    return Controller.extend("root.controller.usuarios.Tarefas", {

        onInit() {
            this.getView().addStyleClass(this.getOwnerComponent().getContentDensityClass());
            const oRouter = this.getOwnerComponent().getRouter();
            var i18n = this.getOwnerComponent().getModel("i18n");
            this.getView().setModel(i18n, "i18n");
            this.createModels();
            oRouter.getRoute("tarefas").attachPatternMatched(this.onPatternMatched, this);
        },

        createModels(){
            this.tarefasModel = new JSONModel([]);
            this.getView().setModel(this.tarefasModel, "tarefas");
        },
        
        onPatternMatched: function () {
            this.listarTarefas()
        },

        onPressAdicionarTarefa(oEvent) {
            if (!this._oDialog) {
                this._oDialog = sap.ui.xmlfragment(
                    "root.view.usuarios.tarefasf",
                    this
                );
                this.getView().addDependent(this._oDialog);
            }
            this._oDialog.open();
        },

        onFecharDialog(oEvent) {
            this._oDialog.close()
        },

        onSalvarTarefa(oEvent) {
            //const tarefa = Fragment.byId("root.view.usuarios.tarefasf", "inputTarefa").getValue();
            const tarefa = sap.ui.getCore().byId("inputTarefa").getValue();
            UsuariosServico.cadastrarTarefas(tarefa)
                .then((data) => {
                    MessageToast.show("Salvo com sucesso");
                    this.listarTarefas();
                    this._oDialog.close();
                })
                .catch((error) => {
                    MessageToast.show(error.mensagem)
                })
        },

        onPressDeletarTarefa(oEvent){
            const oItem = oEvent.getSource();
            const oData = oItem.getBindingContext("tarefas").getObject();
            const id = oData.id;
            UsuariosServico.removerTarefaId(id)
            .then((data) =>{
                 MessageToast.show("Deletado com sucesso");
                 this.listarTarefas();
            })
            .catch((error) => {
                MessageToast.show(error.mensagem)
            })

        },

        listarTarefas() {
            UsuariosServico.obterTarefas()
            .then((data) =>{
                this.tarefasModel.setData(data)
            })
        }

    });
});