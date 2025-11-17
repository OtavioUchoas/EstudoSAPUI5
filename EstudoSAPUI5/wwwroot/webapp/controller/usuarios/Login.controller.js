sap.ui.define([
    "sap/ui/core/mvc/Controller",
    "sap/ui/model/json/JSONModel",
    "sap/m/MessageToast",
    "sap/m/MessageBox",
    "root/services/usuarios/UsuariosServico"
], (Controller, JSONModel,MessageToast, MessageBox, UsuariosServico) => {
    "use strict";

    return Controller.extend("root.controller.usuarios.Login",{

    onInit(){
        this.getView().addStyleClass(this.getOwnerComponent().getContentDensityClass());
        const oRouter = this.getOwnerComponent().getRouter();
        oRouter.getRoute("login").attachPatternMatched(this.onPatternMatched, this);

    },
    
    onCadastrarButtonPress(OEvent){
        const oItem = OEvent.getSource();
        const oData = oItem.getBindingContext("usuarios");
        const oRouter = this.getOwnerComponent().getRouter();
        oRouter.navTo("cadastro");
    },

    onLoginButtonPress(OEvent){
         const email = this.byId("inputEmail").getValue();
         const senha = this.byId("inputSenha").getValue();
         UsuariosServico.loginUsuario(email, senha)
            .then((data) =>{
            MessageToast.show("Usuario logado com sucesso!");
            const oRouter = this.getOwnerComponent().getRouter();
            oRouter.navTo("tarefas");
        })
        .catch(function(error){
            MessageToast.show(error.mensagem);
        });

        }
    }
)});