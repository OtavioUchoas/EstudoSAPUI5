sap.ui.define([
    "sap/m/MessageToast",
], function (MessageToast) {
    "use strict";

    const basePath = window.location.hostname === "127.0.0.1"
        ? "https://localhost:7259"
        : "";

    const endpointTodos = `${basePath}`;

    return {

        loginUsuario(email, password) {
            const payload = { email, password };

            return new Promise(function (resolve, reject) {
                fetch(`${endpointTodos}/login`, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(payload)
                })
                    .then(async function (response) {
                        if (!response.ok) {
                            const erroMsg = await response.json();
                            reject(erroMsg);
                            return;
                        }
                        return response.json();
                    })
                    .then(function (data) {
                        localStorage.setItem("token", data.token);
                        resolve(data);
                    })
                    .catch(function (error) {
                        reject(error.mensagem);
                    });
            });
        },

        cadastrarUsuario(email, password, Username) {
            const group = { email, password, Username };

            return new Promise(function (resolve, reject) {
                fetch(`${endpointTodos}/cadastrar`, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(group)
                })
                    .then(async function (response) {
                        if (!response.ok) {
                            const erroMsg = await response.json();
                            reject(erroMsg);
                            return;
                        }
                        resolve();
                    })
                    .catch(function (error) {
                        reject(error.mensagem);
                    });
            });
        },

        cadastrarTarefas(DescriçãoTarefa) {
            const desc = { DescriçãoTarefa };

            return new Promise(function (resolve, reject) {
                const token = localStorage.getItem("token");

                fetch(`${endpointTodos}/tarefas`, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "Authorization": `Bearer ${token}`
                    },
                    body: JSON.stringify(desc)
                })
                    .then(async function (response) {
                        if (!response.ok) {
                            const erroMsg = await response.json();
                            reject(erroMsg);
                            return;
                        }
                        resolve();
                    })
                    .catch(function (error) {
                        reject(error.mensagem);
                    });
            });
        },

        obterTarefas() {
            return new Promise((resolve, reject) => {

                const token = localStorage.getItem("token");

                fetch(`${endpointTodos}/tarefas`, {
                    method: "GET",
                    headers: {
                        "Content-Type": "application/json",
                        "Authorization": `Bearer ${token}`
                    }
                })
                    .then(async function (response) {
                        if (!response.ok) {
                            const erroMsg = await response.json();
                            reject(erroMsg);
                            return;
                        }
                        resolve(await response.json());
                    })
                    .catch((error) => {
                        reject(error.mensagem);
                    });
            });
        },

        removerTarefaId(id){
            return new Promise((resolve, reject) =>{
                const token = localStorage.getItem("token");
                fetch(`${endpointTodos}/delete/${id}`, {
                    method: "DELETE",
                    headers: {
                        "Content-Type": "application/json",
                        "Authorization": `Bearer ${token}`
                    }
                })
                .then(async function (response) {
                        if (!response.ok) {
                            const erroMsg = await response.json();
                            reject(erroMsg);
                            return;
                        }
                        resolve();
                    })
                    .catch((error) => {
                        reject(error.mensagem);
                    });
            })
        }

    };
})