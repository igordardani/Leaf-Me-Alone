using System;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    void Start()
    {
        // Sempre que o jogo abrir, ele checa quanto tempo o jogador ficou fora
        CheckOfflineTime();
    }

    // Esse método é chamado automaticamente pelo Unity quando o jogo é fechado/minimizado
    void OnApplicationQuit()
    {
        // Salva o momento exato da saída usando as preferências do jogador
        PlayerPrefs.SetString("LastSession", DateTime.Now.ToString());
        PlayerPrefs.Save();
        Debug.Log("Jogo fechado. Horário salvo: " + DateTime.Now.ToString());
    }

    void CheckOfflineTime()
    {
        // Verifica se existe um salvamento anterior
        if (PlayerPrefs.HasKey("LastSession"))
        {
            // Puxa a string salva e converte de volta para o formato de Data/Hora
            DateTime lastSession = DateTime.Parse(PlayerPrefs.GetString("LastSession"));
            
            // Calcula a diferença entre o momento atual e a última sessão
            TimeSpan timeAway = DateTime.Now - lastSession;
            
            Debug.Log($"Você ficou fora por: {timeAway.TotalMinutes} minutos.");
            
            // FUTURO: Aqui chamaremos a função para fazer a planta crescer baseada nesses minutos!
        }
        else
        {
            Debug.Log("Primeira vez abrindo o jogo. Bem-vindo!");
        }
    }
}