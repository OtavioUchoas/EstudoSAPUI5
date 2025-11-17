sap.ui.define([
    "sap/ui/core/mvc/Controller",
    "sap/ui/core/routing/History",
    "sap/m/MessageToast",
    "sap/ui/model/json/JSONModel",
    "root/services/usuarios/UsuariosServico"
], (Controller, History, MessageToast, JSONModel, UsuariosServico) => {
    "use strict";

    return Controller.extend("root.controller.usuarios.Cadastro", {

        onInit() {
            this.createModels();
            const oRouter = this.getOwnerComponent().getRouter();
            oRouter.getRoute("cadastro").attachPatternMatched(this.onPatternMatched, this);

        },
        createModels() {
            this.cadastroModel = new JSONModel({});
            this.getView().setModel(this.cadastroModel, "cadastroModel");
        },

        onPatternMatched(){
            this.cadastroModel.setData({});
        },


        onLoginButtonPress(OEvent) {
            const oItem = OEvent.getSource();
            const oData = oItem.getBindingContext("usuarios");
            const oRouter = this.getOwnerComponent().getRouter();
            console.log("ta funcionando?")
            oRouter.navTo("login");
        },

        onCadastrarButtonPress(OEvent) {
            const data = this.cadastroModel.getData();
            const email = data.email;
            const password = data.password;
            const Username = data.user;
            UsuariosServico.cadastrarUsuario(email, password, Username)
                .then((data) => {
                    MessageToast.show("Usuario cadastrado com sucesso!");
                    this.onLoginButtonPress(OEvent);
                })
                .catch(function (error) {
                    MessageToast.show(error.mensagem);
                });


        }

    })
});