import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Injectable({
    providedIn: 'root'
})
export class Api {
    protected urlBase;

    constructor(protected http: HttpClient) {
        this.urlBase = environment.baseUrl;
    }

    protected createOptions() {
        let headers = new HttpHeaders({ responseType: 'json' });
        //headers = headers.append('Authorization', `Bearer ${this.getToken()}`);
        const httpOptions = {
            headers
        };
        return httpOptions;
    }

    private getToken() {
        // no voy a implementar auth 
    }
}