"use client"

import { useState, useEffect, useRef } from "react"
import { Leaf } from "lucide-react"

const GREEN_TIPS = [
  "Optimisez vos images Docker pour réduire la consommation d'énergie.",
  "Supprimez les branches Git inutilisées pour alléger le stockage des serveurs.",
  "Privilégiez des runners CI/CD alimentés par des énergies renouvelables.",
  "Utilisez le cache de votre pipeline pour éviter les recompilations inutiles.",
  "Planifiez vos tâches lourdes pendant les heures creuses du réseau électrique.",
  "Réduisez la taille de vos artefacts de build pour économiser de la bande passante.",
  "Configurez des politiques de rétention pour vos logs afin de limiter le stockage.",
  "Utilisez des images de base légères comme Alpine pour vos conteneurs.",
  "Évitez les builds automatiques sur chaque petit commit, privilégiez les PR.",
  "Désactivez les services inutiles dans vos environnements de test.",
  "Le code le plus écologique est celui que l'on n'écrit pas : visez la simplicité.",
  "Utilisez des outils de linting pour éviter les boucles inefficaces en production.",
  "Favorisez le multi-stage builds dans Docker pour ne garder que l'essentiel.",
  "Éteignez vos environnements de staging durant le week-end.",
  "Analysez régulièrement l'impact carbone de votre infrastructure.",
  "Un serveur inactif consomme encore 30% de sa puissance maximale.",
  "Compressez vos assets avant déploiement pour réduire le transfert réseau.",
  "Utilisez des CDN pour rapprocher le contenu des utilisateurs.",
  "Préférez les formats d'image modernes comme WebP ou AVIF.",
  "Mettez en cache les dépendances npm/pip entre les builds CI.",
  "Un pipeline bien optimisé peut réduire de 60% sa consommation énergétique.",
  "Utilisez des tests parallèles pour réduire le temps total de pipeline.",
  "Supprimez les conteneurs Docker orphelins après chaque exécution.",
  "Limitez la mémoire allouée aux conteneurs au strict nécessaire.",
  "Préférez les langages compilés pour les tâches intensives en CPU.",
  "Le streaming de logs consomme moins que le stockage de fichiers volumineux.",
  "Utilisez git shallow clone dans vos pipelines pour économiser la bande passante.",
  "Regroupez vos jobs CI quand c'est possible pour réduire le nombre de conteneurs.",
  "Activez la compression gzip sur vos serveurs web.",
  "Chaque requête HTTP inutile est de l'énergie gaspillée.",
  "Préférez les webhooks aux polling pour les notifications CI/CD.",
  "Utilisez des variables d'environnement plutôt que des fichiers de config volumineux.",
  "Un index de base de données bien conçu réduit la charge CPU du serveur.",
  "Évitez les dépendances inutiles dans votre package.json.",
  "Le lazy loading réduit la consommation initiale de bande passante.",
  "Utilisez HTTP/2 pour multiplexer les requêtes sur une seule connexion.",
  "Préférez les requêtes SQL optimisées aux ORM mal configurés.",
  "Nettoyez régulièrement les images Docker non utilisées sur vos serveurs.",
  "Un build incrémental consomme 10x moins qu'un build complet.",
  "Utilisez des health checks pour éviter de gaspiller des ressources sur des services morts.",
  "Le mode sombre des interfaces réduit la consommation des écrans OLED.",
  "Préférez les architectures serverless pour les charges de travail intermittentes.",
  "Utilisez des queues de messages pour lisser les pics de charge.",
  "Compressez vos bases de données régulièrement pour libérer de l'espace.",
  "Évitez les imports wildcard qui chargent des modules entiers inutilement.",
  "Utilisez le tree-shaking pour éliminer le code mort de vos bundles.",
  "Un fichier .dockerignore bien configuré accélère vos builds de 40%.",
  "Préférez les connexions persistantes aux connexions éphémères.",
  "Utilisez des timeouts appropriés pour libérer les ressources bloquées.",
  "Le code review aide à détecter les anti-patterns énergivores.",
  "Automatisez la suppression des ressources cloud temporaires.",
  "Utilisez des profils de build différents pour dev et production.",
  "Les tests unitaires consomment 100x moins que les tests end-to-end.",
  "Préférez les formats binaires (protobuf) au JSON pour les API internes.",
  "Réduisez la fréquence de vos cron jobs au strict nécessaire.",
  "Un bon .gitignore évite de versionner des fichiers volumineux inutiles.",
  "Utilisez des workers dédiés plutôt que des processus lourds pour les tâches async.",
  "Le prefetching intelligent réduit les temps de chargement sans gaspiller.",
  "Évitez les boucles infinies de retry sans backoff exponentiel.",
  "Utilisez des connection pools pour réduire l'overhead des connexions DB.",
  "Chaque Mo de RAM inutilisé est de l'énergie gaspillée en datacenter.",
  "Préférez les algorithmes O(n) aux O(n²) pour les grands jeux de données.",
  "Utilisez des SSD plutôt que des HDD pour réduire la consommation I/O.",
  "Le code mort dans votre codebase augmente le temps de compilation.",
  "Utilisez des feature flags pour éviter de déployer du code inutile.",
  "Préférez les micro-services légers aux monolithes surdimensionnés.",
  "Un bon monitoring évite de sur-provisionner les ressources cloud.",
  "Utilisez des images Docker multi-arch pour éviter l'émulation coûteuse.",
  "Le garbage collection mal configuré peut doubler la consommation mémoire.",
  "Préférez les bases de données embarquées (SQLite) pour les petits projets.",
  "Utilisez des reverse proxies avec cache pour réduire la charge backend.",
  "Chaque pipeline CI/CD qui échoue est de l'énergie perdue.",
  "Optimisez vos requêtes N+1 pour réduire les appels base de données.",
  "Utilisez des conteneurs éphémères qui se détruisent après usage.",
  "Le PUE moyen d'un datacenter est de 1.58 : chaque watt compte double.",
  "Préférez les régions cloud avec un mix énergétique bas carbone.",
  "Utilisez des auto-scalers pour adapter les ressources à la demande réelle.",
  "Un commit bien structuré évite les reverts et rebuilds inutiles.",
  "Utilisez des sparse checkouts pour ne cloner que les fichiers nécessaires.",
  "Le carbone embarqué d'un serveur représente 40% de son empreinte totale.",
  "Préférez les tests de snapshot aux tests visuels pixel par pixel.",
  "Utilisez des build matrices intelligentes plutôt que de tout tester partout.",
  "Chaque dépendance ajoutée augmente le temps de build et l'empreinte carbone.",
  "Utilisez des registres Docker privés proches de vos runners.",
  "Le hot-reload en développement évite des milliers de rebuilds par jour.",
  "Préférez les protocoles binaires (gRPC) aux protocoles texte (REST/JSON).",
  "Utilisez des TTL sur vos caches pour éviter le stockage infini.",
  "Un pipeline de 10 minutes exécuté 50 fois/jour = 8h de calcul quotidien.",
  "Utilisez des runners spot/preemptible pour les jobs non critiques.",
  "Le code bien documenté évite les sessions de debug énergivores.",
  "Préférez les notifications push aux polling réguliers.",
  "Utilisez des batch inserts plutôt que des inserts unitaires en base.",
  "Chaque image Docker non taguée qui traîne consomme du stockage.",
  "Utilisez des build caches distribués pour les équipes multi-sites.",
  "Le pair programming réduit les bugs et donc les cycles de correction.",
  "Préférez les tests en mémoire aux tests nécessitant des services externes.",
  "Utilisez des linters de Dockerfile pour optimiser vos images.",
  "Un bon README évite des heures de reverse engineering énergivores.",
  "Mesurez avant d'optimiser : ce qui ne se mesure pas ne s'améliore pas.",
  "Chaque octet transféré sur le réseau a un coût carbone.",
  "Utilisez des stratégies de déploiement blue/green pour éviter les rollbacks.",
]

interface Bubble {
  id: number
  tip: string
  slot: number
  phase: "in" | "visible" | "out"
}

// 3 slots fixes qui ne se chevauchent jamais
const SLOTS = [
  { left: "2%",  top: "4%" },
  { left: "38%", top: "38%" },
  { left: "4%",  top: "72%" },
]

export function GreenTipsBubbles() {
  const [bubbles, setBubbles] = useState<Bubble[]>([])
  const idRef = useRef(0)
  const usedRef = useRef<Set<number>>(new Set())
  const slotRef = useRef(0)

  useEffect(() => {
    function getRandomTip(): string {
      if (usedRef.current.size >= GREEN_TIPS.length) {
        usedRef.current = new Set()
      }
      const available = Array.from({ length: GREEN_TIPS.length }, (_, i) => i).filter(
        (i) => !usedRef.current.has(i)
      )
      const idx = available[Math.floor(Math.random() * available.length)]
      usedRef.current.add(idx)
      return GREEN_TIPS[idx]
    }

    function addBubble() {
      const id = idRef.current++
      const slot = slotRef.current % SLOTS.length
      slotRef.current++

      const bubble: Bubble = {
        id,
        tip: getRandomTip(),
        slot,
        phase: "in",
      }

      setBubbles((prev) => {
        // Retirer toute bulle qui occupe le même slot
        const kept = prev.filter((b) => b.slot !== slot)
        return [...kept, bubble]
      })

      setTimeout(() => {
        setBubbles((prev) =>
          prev.map((b) => (b.id === id ? { ...b, phase: "visible" as const } : b))
        )
      }, 50)

      setTimeout(() => {
        setBubbles((prev) =>
          prev.map((b) => (b.id === id ? { ...b, phase: "out" as const } : b))
        )
      }, 6500)

      setTimeout(() => {
        setBubbles((prev) => prev.filter((b) => b.id !== id))
      }, 7300)
    }

    addBubble()
    const interval = setInterval(addBubble, 2800)
    return () => clearInterval(interval)
  }, [])

  return (
    <div className="relative w-full h-52 overflow-hidden rounded-xl mt-3">
      {bubbles.map((bubble) => (
        <div
          key={bubble.id}
          className="absolute max-w-[55%] rounded-2xl border border-green-500/20 bg-green-500/10 backdrop-blur-sm px-4 py-2.5 shadow-lg shadow-green-500/5"
          style={{
            left: SLOTS[bubble.slot].left,
            top: SLOTS[bubble.slot].top,
            opacity: bubble.phase === "visible" ? 1 : 0,
            transform: `scale(${bubble.phase === "visible" ? 1 : 0.85})`,
            transition: "opacity 0.6s ease, transform 0.6s ease",
          }}
        >
          <div className="flex items-start gap-2">
            <Leaf className="h-3.5 w-3.5 text-green-500 shrink-0 mt-0.5" />
            <p className="text-[11px] leading-relaxed text-green-300/90">
              {bubble.tip}
            </p>
          </div>
        </div>
      ))}
    </div>
  )
}
