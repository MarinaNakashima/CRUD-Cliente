import { TypeSession } from "../../enums/enumTypeSession";


export class SessionLocalStorage {

    public static set(key: string, value: string) {
        sessionStorage.setItem(key, value);
    }

    public static clearAll() {
        sessionStorage.clear();
        sessionStorage.removeItem("log")
    }

    public static get(key: string) {
        const data = sessionStorage.getItem(key);
        if (data)
            return JSON.parse(data);
        else
            return null;
    }

    public static getInfo(key: string) {
        const data = sessionStorage.getItem(key);
        if (data){
            return data;
        }

        return "";
    }
    
    public static reset() {
        sessionStorage.removeItem(TypeSession.externaldatabaserefid);
        sessionStorage.removeItem(TypeSession.document);
    }

    public static setCustomStyle(custom: any) {
        this.set("custon", JSON.stringify(custom));
    }

}
