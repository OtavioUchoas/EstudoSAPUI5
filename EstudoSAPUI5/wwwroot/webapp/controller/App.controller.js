sap.ui.define([
    "sap/ui/core/mvc/Controller"
], (Controller) => {
    "use strict";

    return Controller.extend("root.controller.App", {

        onInit() {
            this.getView().addStyleClass(this.getOwnerComponent().getContentDensityClass());
        },

        onPressDeslogar(oEvent){
            localStorage.removeItem("token");
            localStorage.clear();
            const oRouter = this.getOwnerComponent().getRouter();
            oRouter.navTo("login");
        }

    });
});